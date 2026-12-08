namespace KaiPortalMvc.Models
{
    public class JadwalKereta
    {
        public string KodeKereta { get; set; } = string.Empty;
        public string NamaKereta { get; set; } = string.Empty;
        public string Kelas { get; set; } = string.Empty;
        public string StasiunAsal { get; set; } = string.Empty;
        public string KodeAsal { get; set; } = string.Empty;
        public string StasiunTujuan { get; set; } = string.Empty;
        public string KodeTujuan { get; set; } = string.Empty;
        public string JamBerangkat { get; set; } = string.Empty;
        public string JamTiba { get; set; } = string.Empty;
        public string Durasi { get; set; } = string.Empty;
        public int Harga { get; set; }
        public int SisaKursi { get; set; }
    }

    public class PencarianKeretaViewModel
    {
        public string? Asal { get; set; }
        public string? Tujuan { get; set; }
        public string? Kelas { get; set; }
        public string TanggalBerangkat { get; set; } = DateTime.Today.AddDays(1).ToString("yyyy-MM-dd");
        public int JumlahPenumpang { get; set; } = 1;
        public List<string> DaftarStasiun { get; set; } = new();
        public List<JadwalKereta> HasilJadwal { get; set; } = new();
    }
}