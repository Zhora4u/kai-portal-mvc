namespace KaiPortalMvc.Models
{
    public class GapekaStop
    {
        public string StationCode { get; set; } = string.Empty;
        public string StationName { get; set; } = string.Empty;
        public string Departure { get; set; } = string.Empty;
        public string Arrival { get; set; } = string.Empty;
        public int DepartureMinute { get; set; } = -1;
        public int ArrivalMinute { get; set; } = -1;
        public string RecommendedCarriage { get; set; } = string.Empty;
        public bool IsTransitHub { get; set; }
    }

    public class GapekaTrain
    {
        public string TrainNumber { get; set; } = string.Empty;
        public string Relation { get; set; } = string.Empty;
        public List<GapekaStop> Stops { get; set; } = new();
    }

    public class GapekaLine
    {
        public string LineId { get; set; } = string.Empty;
        public string LineName { get; set; } = string.Empty;
        public string LineColor { get; set; } = string.Empty;
        public List<GapekaTrain> Trains { get; set; } = new();
    }

    public class GapekaRoot
    {
        public List<GapekaLine> Lines { get; set; } = new();
    }

    public class StationOption
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Label => string.IsNullOrWhiteSpace(Code) ? Name : $"{Name} ({Code})";
    }

    public class JadwalKrl
    {
        public string LineId { get; set; } = string.Empty;
        public string LineName { get; set; } = string.Empty;
        public string LineColor { get; set; } = string.Empty;
        public string TrainNumber { get; set; } = string.Empty;
        public string Relation { get; set; } = string.Empty;
        public string OriginCode { get; set; } = string.Empty;
        public string OriginName { get; set; } = string.Empty;
        public string DestinationCode { get; set; } = string.Empty;
        public string DestinationName { get; set; } = string.Empty;
        public string DepartureTime { get; set; } = string.Empty;
        public string ArrivalTime { get; set; } = string.Empty;
        public string PlatformDeadlineTime { get; set; } = string.Empty;
        public int DepartureMinute { get; set; } = -1;
        public int ArrivalMinute { get; set; } = -1;
        public int DurationMinutes { get; set; }
        public string DurationText { get; set; } = string.Empty;
        public string RecommendedCarriage { get; set; } = string.Empty;
        public bool DestinationIsTransitHub { get; set; }
        public string PreviousStationName { get; set; } = string.Empty;
        public string PreviousStationTime { get; set; } = string.Empty;
        public string TripKey => $"{LineId}-{TrainNumber}-{OriginCode}-{DestinationCode}-{DepartureTime}";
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

    public class LineSummary
    {
        public string LineId { get; set; } = string.Empty;
        public string LineName { get; set; } = string.Empty;
        public string LineColor { get; set; } = string.Empty;
        public int TrainCount { get; set; }
        public List<StationOption> Stations { get; set; } = new();
        public int StationCount => Stations.Count;
    }

    public class LineFormationInfo
    {
        public string LineId { get; set; } = string.Empty;
        public string CarCount { get; set; } = "Tidak tercantum";
        public string Formation { get; set; } = "Tidak tersedia";
        public string FleetNote { get; set; } = string.Empty;
        public string SerialNote { get; set; } = "Nomor seri rangkaian per KA tidak dipublikasikan.";
        public string SourceName { get; set; } = string.Empty;
        public string SourceUrl { get; set; } = string.Empty;
        public string SourceDate { get; set; } = string.Empty;
    }

    public class CommuterViewModel
    {
        public string? Origin { get; set; }
        public string? Destination { get; set; }
        public string? TimeFrom { get; set; }
        public string? TimeTo { get; set; }
        public List<StationOption> Stations { get; set; } = new();
        public List<JadwalKrl> Jadwal { get; set; } = new();
        public bool HasDirectRoute { get; set; }
        public int TotalDirectTrips { get; set; }
        public JadwalKrl? LastTrain { get; set; }
        public List<TipeArmada> DaftarKrl { get; set; } = new();
        public List<TipeKajj> DaftarKajj { get; set; } = new();
        public List<LineFormationInfo> LineFormations { get; set; } = new();
        public List<LineSummary> LineSummaries { get; set; } = new();

        public LineFormationInfo? GetLineFormation(string? lineId)
        {
            return LineFormations.FirstOrDefault(f => string.Equals(f.LineId, lineId, StringComparison.OrdinalIgnoreCase));
        }
    }
}
