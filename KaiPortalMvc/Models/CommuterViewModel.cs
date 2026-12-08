namespace KaiPortalMvc.Models
{
    public class JadwalKrl
    {
        public string NomorKa { get; set; } = string.Empty;
        public string Berangkat { get; set; } = string.Empty;
        public string Tiba { get; set; } = string.Empty;
        public string Blok { get; set; } = string.Empty;
    }

    public class TipeArmada
    {
        public string Nama { get; set; } = string.Empty;
        public string Asal { get; set; } = string.Empty;
        public string Tahun { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Keterangan { get; set; } = string.Empty;
        public string WarnaBadan { get; set; } = string.Empty;
        public string WarnaAksen { get; set; } = string.Empty;
    }

    public class TipeKajj
    {
        public string Nama { get; set; } = string.Empty;
        public string Rute { get; set; } = string.Empty;
        public string Kelas { get; set; } = string.Empty;
        public string Keterangan { get; set; } = string.Empty;
        public string WarnaBadan { get; set; } = string.Empty;
        public string WarnaAksen { get; set; } = string.Empty;
    }

    public class CommuterViewModel
    {
        public List<JadwalKrl> Jadwal { get; set; } = new();
        public List<TipeArmada> DaftarKrl { get; set; } = new();
        public List<TipeKajj> DaftarKajj { get; set; } = new();
    }
}
