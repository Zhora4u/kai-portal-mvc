[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [string] $FtpHost,

    [Parameter(Mandatory = $true)]
    [string] $FtpUser,

    [string] $RemotePath = '/',

    [ValidateSet('ftps', 'ftp')]
    [string] $Mode = 'ftps',

    [int] $Port = 21,

    [string] $LocalPublish = '',

    [switch] $SkipPublish,

    [switch] $SkipOffline
)

$ErrorActionPreference = 'Stop'

$scriptRoot = $PSScriptRoot
if ([string]::IsNullOrWhiteSpace($scriptRoot) -and $MyInvocation.MyCommand.Path) {
    $scriptRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
}
if ([string]::IsNullOrWhiteSpace($scriptRoot)) {
    $scriptRoot = (Get-Location).Path
}

if ([string]::IsNullOrWhiteSpace($LocalPublish)) {
    $LocalPublish = Join-Path $scriptRoot 'publish'
}

$projectPath = Join-Path $scriptRoot 'KaiPortalMvc\KaiPortalMvc.csproj'

if (-not $SkipPublish) {
    Write-Host 'Publishing Release build...' -ForegroundColor Cyan
    dotnet publish $projectPath -c Release -o $LocalPublish
    if ($LASTEXITCODE -ne 0) {
        throw 'dotnet publish gagal. Perbaiki error build lalu coba lagi.'
    }
}

if (-not (Test-Path -LiteralPath $LocalPublish)) {
    throw "Folder publish tidak ditemukan: $LocalPublish"
}

if (-not (Test-Path -LiteralPath (Join-Path $LocalPublish 'web.config'))) {
    throw "web.config tidak ditemukan di $LocalPublish. Publish tidak lengkap untuk IIS/MonsterASP."
}

$publishRoot = (Resolve-Path -LiteralPath $LocalPublish).Path

$password = $env:MONSTER_FTP_PASSWORD
if ([string]::IsNullOrEmpty($password)) {
    $secure = Read-Host "Password FTP untuk $FtpUser" -AsSecureString
    $bstr = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($secure)
    try {
        $password = [Runtime.InteropServices.Marshal]::PtrToStringBSTR($bstr)
    }
    finally {
        [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($bstr)
    }
}

if ([string]::IsNullOrEmpty($password)) {
    throw 'Password FTP kosong.'
}

$enableSsl = ($Mode -eq 'ftps')
$remoteBase = if ([string]::IsNullOrWhiteSpace($RemotePath) -or $RemotePath -eq '/') {
    ''
}
else {
    '/' + $RemotePath.Trim('/')
}

$createdDirectories = [System.Collections.Generic.HashSet[string]]::new([System.StringComparer]::OrdinalIgnoreCase)

function New-FtpRequest {
    param(
        [string] $Uri,
        [string] $Method
    )

    $request = [System.Net.FtpWebRequest]::Create($Uri)
    $request.Credentials = [System.Net.NetworkCredential]::new($FtpUser, $password)
    $request.Method = $Method
    $request.UseBinary = $true
    $request.UsePassive = $true
    $request.EnableSsl = $enableSsl
    $request.KeepAlive = $false
    $request.Timeout = 60000
    $request.ReadWriteTimeout = 60000
    return $request
}

function Ensure-FtpDirectory {
    param([string] $RelativeDirectory)

    $normalized = ($RelativeDirectory -replace '\\', '/').Trim('/')
    if ([string]::IsNullOrWhiteSpace($normalized)) {
        return
    }

    $current = $remoteBase
    foreach ($segment in $normalized.Split('/')) {
        if ([string]::IsNullOrWhiteSpace($segment)) {
            continue
        }

        $current = $current.TrimEnd('/') + '/' + $segment
        $uri = "ftp://$FtpHost`:$Port$current"

        if ($createdDirectories.Contains($uri)) {
            continue
        }

        $request = New-FtpRequest -Uri $uri -Method ([System.Net.WebRequestMethods+Ftp]::MakeDirectory)
        try {
            $response = $request.GetResponse()
            $response.Close()
        }
        catch {
        }

        [void] $createdDirectories.Add($uri)
    }
}

function Send-FtpFile {
    param(
        [string] $LocalFile,
        [string] $RemoteUri
    )

    $request = New-FtpRequest -Uri $RemoteUri -Method ([System.Net.WebRequestMethods+Ftp]::UploadFile)
    $request.ContentLength = (Get-Item -LiteralPath $LocalFile).Length

    $stream = $request.GetRequestStream()
    try {
        $fileStream = [System.IO.File]::OpenRead($LocalFile)
        try {
            $fileStream.CopyTo($stream)
        }
        finally {
            $fileStream.Dispose()
        }
    }
    finally {
        $stream.Dispose()
    }

    $response = $request.GetResponse()
    $response.Close()
}

function Remove-FtpFile {
    param([string] $RemoteUri)

    try {
        $request = New-FtpRequest -Uri $RemoteUri -Method ([System.Net.WebRequestMethods+Ftp]::DeleteFile)
        $response = $request.GetResponse()
        $response.Close()
    }
    catch {
        Write-Warning "Gagal menghapus $RemoteUri : $($_.Exception.Message)"
    }
}

$offlineUri = "ftp://$FtpHost`:$Port$remoteBase/app_offline.htm"
$offlineFile = Join-Path ([System.IO.Path]::GetTempPath()) 'kai_app_offline.htm'
$offlineUploaded = $false
$files = @(Get-ChildItem -LiteralPath $publishRoot -Recurse -File)
$total = $files.Count
$index = 0

try {
    if (-not $SkipOffline) {
        $offlineHtml = '<!doctype html><html lang="id"><head><meta charset="utf-8"><meta name="robots" content="noindex"><title>Sedang diperbarui</title></head><body style="font-family:sans-serif;padding:2rem"><h1>Sedang diperbarui</h1><p>Situs sedang diperbarui. Coba lagi beberapa saat.</p></body></html>'
        [System.IO.File]::WriteAllText($offlineFile, $offlineHtml, [System.Text.UTF8Encoding]::new($false))
        Send-FtpFile -LocalFile $offlineFile -RemoteUri $offlineUri
        $offlineUploaded = $true
        Write-Host 'Situs ditandai offline sementara (app_offline.htm).' -ForegroundColor Yellow
    }

    Write-Host "Mengunggah $total file ke $FtpHost$remoteBase ..." -ForegroundColor Cyan

    foreach ($file in $files) {
        $relative = $file.FullName.Substring($publishRoot.Length) -replace '\\', '/'
        $relative = $relative -replace '^/+', ''

        $relativeDirectory = [System.IO.Path]::GetDirectoryName($relative)
        if ($relativeDirectory) {
            $relativeDirectory = $relativeDirectory -replace '\\', '/'
            Ensure-FtpDirectory -RelativeDirectory $relativeDirectory
        }

        $remoteUri = "ftp://$FtpHost`:$Port$remoteBase/$relative"
        Send-FtpFile -LocalFile $file.FullName -RemoteUri $remoteUri

        $index++
        Write-Progress -Activity 'Upload ke MonsterASP' -Status "$index / $total : $relative" -PercentComplete (($index / $total) * 100)
    }

    Write-Progress -Activity 'Upload ke MonsterASP' -Completed
    Write-Host "Selesai. $index file terunggah." -ForegroundColor Green
}
finally {
    if (Test-Path -LiteralPath $offlineFile) {
        Remove-Item -LiteralPath $offlineFile -Force -ErrorAction SilentlyContinue
    }

    if ($offlineUploaded) {
        Remove-FtpFile -RemoteUri $offlineUri
        Write-Host 'app_offline.htm dihapus, situs kembali online.' -ForegroundColor Green
    }
}
