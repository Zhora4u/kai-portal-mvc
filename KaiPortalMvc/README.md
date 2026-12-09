# KaiPortalMvc

![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core-MVC-512BD4?logo=dotnet&logoColor=white)
![.NET 8](https://img.shields.io/badge/.NET-8-512BD4?logo=dotnet&logoColor=white)
![Bootstrap 5](https://img.shields.io/badge/Bootstrap-5-7952B3?logo=bootstrap&logoColor=white)
![JavaScript](https://img.shields.io/badge/JavaScript-Vanilla-F7DF1E?logo=javascript&logoColor=black)

Portal informasi jadwal KRL Commuter Line Jabodetabek berbasis GAPEKA 2026. Aplikasi ini membantu penumpang mencari perjalanan KRL, memantau kereta terakhir, memasang alarm turun stasiun, serta mengenal formasi gerbong per jalur sebelum naik.

## Ringkasan Aplikasi

KaiPortalMvc adalah aplikasi web ASP.NET Core MVC yang membaca data GAPEKA dari `wwwroot/data/gapeka-krl.json`, lalu menampilkan jadwal, rute, estimasi waktu tempuh, saran posisi gerbong, alarm turun stasiun, dan visualisasi rangkaian KRL. Data yang digunakan adalah data statis GAPEKA hari kerja, bukan data real-time.

## Daftar Fitur Utama

- Pencarian jadwal KRL berdasarkan stasiun asal, tujuan, dan rentang jam berangkat.
- Filter perjalanan langsung per rute dari data GAPEKA `gapeka-krl.json`.
- Last Train Catcher dengan kontras tinggi dan tampilan responsif untuk memantau kereta terakhir dan batas aman sampai di peron.
- Visualisasi dan detail formasi gerbong KRL interaktif per jalur/relasi, termasuk SF8, SF10, dan SF12.
- Informasi gerbong khusus wanita pada posisi depan dan belakang rangkaian sesuai kebijakan KAI Commuter.
- Panel detail rangkaian per line dengan daftar stasiun yang dilayani, jumlah KA, dan catatan sumber data.
- Alarm turun stasiun yang tersimpan di browser, dengan notifikasi, suara, dan getar bila didukung perangkat.
- Mode tema Gelap/Terang (Dark/Light Mode) persisten menggunakan `localStorage` dan sinkron dengan `data-theme` serta `data-bs-theme`.
- Ilustrasi armada KRL dan KA jarak jauh untuk referensi penumpang.

## Tech Stack

- Backend: ASP.NET Core MVC (.NET 8), C#, Razor Views
- Frontend: HTML, CSS, Vanilla JavaScript
- UI Framework: Bootstrap 5
- Data: JSON statis GAPEKA 2026 di `wwwroot/data/gapeka-krl.json`
- Container: Docker

## Struktur Folder Proyek

```text
KaiPortalMvc/
├── Controllers/              # Controller MVC, termasuk HomeController
├── Models/                   # ViewModel dan model jadwal
├── Services/                 # IGapekaScheduleService dan implementasinya
├── Views/                    # Razor Views, termasuk Home/Krl.cshtml
├── wwwroot/
│   ├── css/                  # CSS aplikasi, termasuk commuter.css
│   ├── js/                   # JavaScript, termasuk commuter.js dan commuter-alarm.js
│   └── data/                 # Data GAPEKA, gapeka-krl.json
├── Program.cs                # Konfigurasi pipeline dan service
├── KaiPortalMvc.csproj       # Konfigurasi proyek .NET
├── Dockerfile                # Build dan deployment container
└── README.md
```

## Menjalankan Secara Lokal

Pastikan .NET SDK 8 terpasang, lalu jalankan dari folder proyek:

```bash
dotnet restore
dotnet run
```

Aplikasi akan berjalan pada URL yang ditampilkan terminal, biasanya `http://localhost:5000` atau port lain sesuai konfigurasi.

Catatan: jika perintah dijalankan dari terminal terintegrasi VS Code dan terjadi konflik dengan ekstensi C# Dev Kit/MSBuild, jalankan dari terminal eksternal atau gunakan perintah berikut untuk memastikan build bersih:

```bash
dotnet build -c Release
```

Jika build berhasil tanpa error, jalankan kembali dengan `dotnet run`.

## Build dan Deployment

### Docker

Build image dari root proyek:

```bash
docker build -t kai-portal-mvc .
```

Jalankan container:

```bash
docker run -p 8080:8080 kai-portal-mvc
```

Aplikasi akan tersedia di `http://localhost:8080`.

### Back4app Containers

Proyek sudah menyiapkan `Dockerfile` dan membaca variabel environment `PORT` pada `Program.cs`. Untuk deployment ke Back4app Containers:

1. Push perubahan ke repositori GitHub.
2. Buat aplikasi container di Back4app dari repositori ini.
3. Pastikan build menggunakan `Dockerfile`.
4. Set environment production bila diperlukan (`ASPNETCORE_ENVIRONMENT=Production`).

## Catatan Data

Jadwal diambil dari GAPEKA 2026 hari kerja melalui Atransum. Data bukan real-time dan bukan pengganti jadwal resmi KAI Commuter. Selalu cek kanal resmi KAI Commuter sebelum berangkat.