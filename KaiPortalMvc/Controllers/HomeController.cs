using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using KaiPortalMvc.Models;
using KaiPortalMvc.Services;

namespace KaiPortalMvc.Controllers
{
    public class HomeController : Controller
    {
        private readonly IGapekaScheduleService _gapekaSchedule;

        public HomeController(IGapekaScheduleService gapekaSchedule)
        {
            _gapekaSchedule = gapekaSchedule;
        }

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

        public IActionResult Krl(string? asal, string? tujuan, string? jamMulai, string? jamSampai)
        {
            var stations = _gapekaSchedule.GetStations();
            var defaultOrigin = stations.Any(s => s.Code == "JAKK") ? "JAKK" : stations.FirstOrDefault()?.Code;
            var defaultDestination = stations.Any(s => s.Code == "BOO") ? "BOO" : stations.FirstOrDefault(s => s.Code != defaultOrigin)?.Code;
            var selectedOrigin = string.IsNullOrWhiteSpace(asal) ? defaultOrigin : asal;
            var selectedDestination = string.IsNullOrWhiteSpace(tujuan) ? defaultDestination : tujuan;

            var allJourneys = _gapekaSchedule.Search(selectedOrigin, selectedDestination, null, null);
            var jadwal = _gapekaSchedule.Search(selectedOrigin, selectedDestination, jamMulai, jamSampai);
            var lastTrain = _gapekaSchedule.GetLastTrainOption(selectedOrigin, selectedDestination);

            var viewModel = new CommuterViewModel
            {
                Origin = selectedOrigin,
                Destination = selectedDestination,
                TimeFrom = jamMulai,
                TimeTo = jamSampai,
                Stations = stations.ToList(),
                Jadwal = jadwal.ToList(),
                HasDirectRoute = allJourneys.Count > 0,
                TotalDirectTrips = allJourneys.Count,
                LastTrain = lastTrain,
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
