using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using KaiPortalMvc.Models;

namespace KaiPortalMvc.Controllers
{
    public class HomeController : Controller
    {
        private static readonly List<JadwalKereta> _dataJadwal = new()
        {
            new JadwalKereta
            {
                KodeKereta = "KA-01",
                NamaKereta = "Argo Parahyangan Panoramic",
                Kelas = "Eksekutif",
                StasiunAsal = "Gambir (GMR)",
                KodeAsal = "GMR",
                StasiunTujuan = "Bandung (BD)",
                KodeTujuan = "BD",
                JamBerangkat = "07:25",
                JamTiba = "10:15",
                Durasi = "2j 50m",
                Harga = 350000,
                SisaKursi = 8
            },
            new JadwalKereta
            {
                KodeKereta = "KA-12",
                NamaKereta = "Argo Bromo Anggrek",
                Kelas = "Luxury",
                StasiunAsal = "Gambir (GMR)",
                KodeAsal = "GMR",
                StasiunTujuan = "Surabaya Pasarturi (SBI)",
                KodeTujuan = "SBI",
                JamBerangkat = "08:20",
                JamTiba = "16:25",
                Durasi = "8j 05m",
                Harga = 1250000,
                SisaKursi = 4
            },
            new JadwalKereta
            {
                KodeKereta = "KA-68",
                NamaKereta = "Taksaka Hype Trip",
                Kelas = "Eksekutif",
                StasiunAsal = "Gambir (GMR)",
                KodeAsal = "GMR",
                StasiunTujuan = "Yogyakarta (YK)",
                KodeTujuan = "YK",
                JamBerangkat = "09:20",
                JamTiba = "15:35",
                Durasi = "6j 15m",
                Harga = 560000,
                SisaKursi = 14
            },
            new JadwalKereta
            {
                KodeKereta = "KA-106",
                NamaKereta = "Jayabaya",
                Kelas = "Ekonomi",
                StasiunAsal = "Pasar Senen (PSE)",
                KodeAsal = "PSE",
                StasiunTujuan = "Malang (ML)",
                KodeTujuan = "ML",
                JamBerangkat = "17:25",
                JamTiba = "06:20",
                Durasi = "12j 55m",
                Harga = 340000,
                SisaKursi = 22
            },
            new JadwalKereta
            {
                KodeKereta = "KA-82",
                NamaKereta = "Lodaya",
                Kelas = "Eksekutif",
                StasiunAsal = "Bandung (BD)",
                KodeAsal = "BD",
                StasiunTujuan = "Solo Balapan (SLO)",
                KodeTujuan = "SLO",
                JamBerangkat = "06:55",
                JamTiba = "14:40",
                Durasi = "7j 45m",
                Harga = 470000,
                SisaKursi = 11
            },
            new JadwalKereta
            {
                KodeKereta = "KA-142",
                NamaKereta = "Fajar Utama Solo",
                Kelas = "Ekonomi",
                StasiunAsal = "Pasar Senen (PSE)",
                KodeAsal = "PSE",
                StasiunTujuan = "Yogyakarta (YK)",
                KodeTujuan = "YK",
                JamBerangkat = "05:55",
                JamTiba = "13:15",
                Durasi = "7j 20m",
                Harga = 265000,
                SisaKursi = 31
            }
        };

        private static readonly string _jadwalKrlRaw = @"
05:21|06:49|1150F|Pagi
07:54|09:19|1194|Pagi
08:09|09:33|1198|Pagi
08:18|09:45|1200|Pagi
08:22|09:50|1202|Pagi
08:39|10:07|1206|Pagi
09:44|11:10|1226|Pagi
09:56|11:21|1230|Pagi
10:20|11:45|1236|Pagi
10:39|12:05|1244|Pagi
10:49|12:16|1248|Pagi
11:00|12:23|1250|Siang
14:09|15:36|1312|Siang
14:19|15:44|1314|Siang
14:47|16:12|1326|Siang
14:53|16:19|1328|Siang
14:59|16:24|1330|Siang
15:13|16:39|1334|Sore
15:52|17:17|1346|Sore
16:01|17:27|1348|Sore
16:08|17:33|1350|Sore
16:16|17:43|1352|Sore
16:20|17:47|1354|Sore
16:35|18:02|1356|Sore
16:43|18:08|1358|Sore
16:51|18:18|1360|Sore
16:56|18:23|1362|Sore
17:02|18:28|1364|Sore
17:06|18:35|1366|Sore
17:13|18:39|1368|Sore
17:23|18:48|1370|Sore
17:27|18:54|1372|Sore
17:33|19:00|1374F|Sore
17:45|19:13|1376|Sore
17:49|19:17|1378|Sore
17:57|19:24|1380|Sore
18:06|19:35|1382|Sore
18:15|19:40|1384|Sore
18:22|19:48|1386|Sore
18:27|19:53|1388|Sore
18:33|19:58|1390|Sore
18:41|20:08|1392|Sore
19:00|20:27|1396|Malam
19:09|20:34|1398|Malam
19:24|20:50|1404|Malam
19:28|20:59|1406|Malam
19:37|21:03|1408|Malam
19:45|21:14|1410|Malam
19:54|21:19|1412|Malam
19:58|21:23|1414|Malam
20:02|21:27|1416|Malam
20:19|21:45|1418|Malam
20:26|21:51|1420|Malam
20:35|22:00|1422|Malam
20:39|22:05|1424|Malam
20:47|22:12|1426F|Malam
20:53|22:18|1428|Malam
20:57|22:23|1430|Malam
21:03|22:29|1432|Malam
21:12|22:36|1434|Malam
21:19|22:46|1436|Malam
21:29|22:56|1438|Malam
21:45|23:09|1442|Malam
22:02|23:27|1446|Malam
22:10|23:35|1448|Malam
22:21|23:46|1452|Malam
22:48|00:13|1458|Malam
23:00|00:25|1460|Malam
23:15|00:40|1462|Malam
23:35|00:58|1468|Malam
23:50|01:15|1470|Malam
";

        private static readonly List<TipeArmada> _daftarKrl = new()
        {
            new TipeArmada
            {
                Nama = "Seri 205",
                Asal = "Eks JR East, Jepang",
                Tahun = "1984 sampai 1994",
                Status = "Aktif",
                Keterangan = "Armada terbanyak di lintas Bogor dan menjadi tulang punggung Commuter Line.",
                WarnaBadan = "#c8102e",
                WarnaAksen = "#f2c200"
            },
            new TipeArmada
            {
                Nama = "Seri 6000",
                Asal = "Eks Tokyo Metro, Jepang",
                Tahun = "1968 sampai 1990",
                Status = "Aktif",
                Keterangan = "Kabin lega khas Tokyo Metro, masih melayani lintas Bogor dan sekitarnya.",
                WarnaBadan = "#c8102e",
                WarnaAksen = "#f2c200"
            },
            new TipeArmada
            {
                Nama = "Seri 7000",
                Asal = "Eks Tokyo Metro, Jepang",
                Tahun = "1974 sampai 1989",
                Status = "Sejarah",
                Keterangan = "Beroperasi di Indonesia sejak 2010 dan memasuki masa pensiun pada 2025.",
                WarnaBadan = "#c8102e",
                WarnaAksen = "#f2c200"
            },
            new TipeArmada
            {
                Nama = "Seri 8500",
                Asal = "Eks Tokyu, Jepang",
                Tahun = "1975 sampai 1991",
                Status = "Sejarah",
                Keterangan = "Dikenal lewat rangkaian Jalita, pensiun pada 2025.",
                WarnaBadan = "#c8102e",
                WarnaAksen = "#f2c200"
            },
            new TipeArmada
            {
                Nama = "Seri 203",
                Asal = "Eks JR East, Jepang",
                Tahun = "1982 sampai 1986",
                Status = "Sejarah",
                Keterangan = "Generasi awal KRL AC di Jabodetabek, kini sudah tidak beroperasi.",
                WarnaBadan = "#c8102e",
                WarnaAksen = "#f2c200"
            },
            new TipeArmada
            {
                Nama = "Generasi baru",
                Asal = "INKA EA207 dan CRRC SFC120-V",
                Tahun = "2020-an",
                Status = "Aktif",
                Keterangan = "KRL baru buatan dalam dan luar negeri yang bertahap menggantikan armada lama.",
                WarnaBadan = "#dfe6ee",
                WarnaAksen = "#1f6fb2"
            }
        };

        private static readonly List<TipeKajj> _daftarKajj = new()
        {
            new TipeKajj
            {
                Nama = "Argo Bromo Anggrek",
                Rute = "Gambir ke Surabaya Pasarturi",
                Kelas = "Eksekutif dan Luxury",
                Keterangan = "Kereta unggulan lintas utara Jawa.",
                WarnaBadan = "#0c2340",
                WarnaAksen = "#f26522"
            },
            new TipeKajj
            {
                Nama = "Argo Parahyangan",
                Rute = "Gambir ke Bandung",
                Kelas = "Eksekutif dan Ekonomi",
                Keterangan = "Penghubung Jakarta dan Bandung lewat jalur selatan.",
                WarnaBadan = "#16437e",
                WarnaAksen = "#f26522"
            },
            new TipeKajj
            {
                Nama = "Gajayana",
                Rute = "Gambir ke Malang",
                Kelas = "Eksekutif dan Luxury",
                Keterangan = "Lintas selatan Jawa menuju Malang.",
                WarnaBadan = "#f26522",
                WarnaAksen = "#0c2340"
            },
            new TipeKajj
            {
                Nama = "Taksaka",
                Rute = "Gambir ke Yogyakarta",
                Kelas = "Eksekutif dan Luxury",
                Keterangan = "Layanan malam unggulan menuju Yogyakarta.",
                WarnaBadan = "#0c2340",
                WarnaAksen = "#f26522"
            },
            new TipeKajj
            {
                Nama = "Bima",
                Rute = "Gambir ke Surabaya Gubeng",
                Kelas = "Eksekutif",
                Keterangan = "Lintas selatan melalui Solo dan Yogyakarta.",
                WarnaBadan = "#1f6fb2",
                WarnaAksen = "#0c2340"
            },
            new TipeKajj
            {
                Nama = "Argo Wilis",
                Rute = "Bandung ke Surabaya Gubeng",
                Kelas = "Eksekutif",
                Keterangan = "Lintas selatan dari Bandung menuju Surabaya.",
                WarnaBadan = "#16437e",
                WarnaAksen = "#f26522"
            },
            new TipeKajj
            {
                Nama = "Turangga",
                Rute = "Bandung ke Surabaya Gubeng",
                Kelas = "Eksekutif",
                Keterangan = "Kereta malam cepat Bandung ke Surabaya.",
                WarnaBadan = "#1f6fb2",
                WarnaAksen = "#f26522"
            },
            new TipeKajj
            {
                Nama = "Argo Lawu",
                Rute = "Gambir ke Solo Balapan",
                Kelas = "Eksekutif dan Luxury",
                Keterangan = "Lintas selatan menuju Solo.",
                WarnaBadan = "#0c2340",
                WarnaAksen = "#f26522"
            }
        };

        public IActionResult Index(string? asal, string? tujuan, string? kelas, string? tanggal, int penumpang = 1)
        {
            var semuaStasiun = _dataJadwal
                .SelectMany(j => new[] { j.StasiunAsal, j.StasiunTujuan })
                .Distinct()
                .OrderBy(s => s)
                .ToList();

            var hasil = _dataJadwal.AsQueryable();

            if (!string.IsNullOrWhiteSpace(asal))
                hasil = hasil.Where(j => j.StasiunAsal == asal);

            if (!string.IsNullOrWhiteSpace(tujuan))
                hasil = hasil.Where(j => j.StasiunTujuan == tujuan);

            if (!string.IsNullOrWhiteSpace(kelas))
                hasil = hasil.Where(j => j.Kelas == kelas);

            var viewModel = new PencarianKeretaViewModel
            {
                Asal = asal,
                Tujuan = tujuan,
                Kelas = kelas,
                TanggalBerangkat = string.IsNullOrWhiteSpace(tanggal)
                    ? DateTime.Today.AddDays(1).ToString("yyyy-MM-dd")
                    : tanggal,
                JumlahPenumpang = penumpang < 1 ? 1 : penumpang,
                DaftarStasiun = semuaStasiun,
                HasilJadwal = hasil.ToList()
            };

            return View(viewModel);
        }

        public IActionResult Krl()
        {
            var jadwal = _jadwalKrlRaw
                .Split('\n', StringSplitOptions.RemoveEmptyEntries)
                .Select(l => l.Trim())
                .Where(l => l.Length > 0)
                .Select(l => l.Split('|'))
                .Where(p => p.Length == 4)
                .Select(p => new JadwalKrl
                {
                    Berangkat = p[0],
                    Tiba = p[1],
                    NomorKa = p[2],
                    Blok = p[3]
                })
                .ToList();

            var viewModel = new CommuterViewModel
            {
                Jadwal = jadwal,
                DaftarKrl = _daftarKrl,
                DaftarKajj = _daftarKajj
            };

            return View(viewModel);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}