# Project Knowledge & Skills: KaiPortalMvc

## Tech Stack & Architecture
- Framework: ASP.NET Core MVC (.NET), Razor Views (`.cshtml`), Bootstrap 5, Vanilla JavaScript, Custom CSS.
- Data Source: `wwwroot/data/gapeka-krl.json` berisi jadwal KRL GAPEKA, relasi/line, dan formasi rangkaian (SF8/SF10/SF12).
- Deployment Target: Back4app Containers (via Docker / GitHub atau folder `D:\testcode\publish\`).

## Coding & UI Rules (Mandatory)
1. **Theme Consistency**: Setiap elemen UI baru WAJIB mendukung `[data-theme="light"]` dan `[data-theme="dark"]` menggunakan CSS variables di `wwwroot/css/site.css` dan `wwwroot/css/commuter.css`. Sinkronkan juga `data-bs-theme` pada `<html>`.
2. **Contrast & Readability**: Hindari efek `backdrop-filter: blur()` yang membuat teks menumpuk atau buram. Pastikan rasio kontras teks memenuhi standar WCAG AA pada mode terang maupun gelap.
3. **Clean Workspace**: Jangan memodifikasi folder `obj/`, `bin/`, atau `D:\testcode\publish\` secara manual kecuali saat menjalankan perintah publish resmi.
4. **Verification**: Setelah mengubah kode C#, Razor, atau aset statis, selalu verifikasi kompilasi dengan `dotnet build -c Release` tanpa error (pastikan environment MSBuild C# Dev Kit bersih jika dijalankan dari terminal VS Code).
