using System.Text.Json;
using KaiPortalMvc.Models;

namespace KaiPortalMvc.Services
{
    public interface IGapekaScheduleService
    {
        IReadOnlyList<StationOption> GetStations();
        IReadOnlyList<LineSummary> GetLineSummaries();
        IReadOnlyList<JadwalKrl> Search(string? originCode, string? destinationCode, string? timeFrom, string? timeTo);
        JadwalKrl? GetLastTrainOption(string? originCode, string? destinationCode);
    }

    public class GapekaScheduleService : IGapekaScheduleService
    {
        private readonly IReadOnlyList<GapekaLine> _lines;

        public GapekaScheduleService(IWebHostEnvironment env)
        {
            var path = Path.Combine(env.WebRootPath, "data", "gapeka-krl.json");
            if (!File.Exists(path))
            {
                _lines = Array.Empty<GapekaLine>();
                return;
            }

            var json = File.ReadAllText(path);
            var root = JsonSerializer.Deserialize<GapekaRoot>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            _lines = root?.Lines ?? new List<GapekaLine>();
        }

        public IReadOnlyList<StationOption> GetStations()
        {
            return _lines
                .SelectMany(l => l.Trains)
                .SelectMany(t => t.Stops)
                .GroupBy(s => s.StationCode)
                .Select(g => new StationOption
                {
                    Code = g.Key,
                    Name = g.First().StationName
                })
                .OrderBy(s => s.Name)
                .ToList();
        }

        public IReadOnlyList<LineSummary> GetLineSummaries()
        {
            return _lines.Select(line => new LineSummary
            {
                LineId = line.LineId,
                LineName = line.LineName,
                LineColor = line.LineColor,
                TrainCount = line.Trains.Count,
                Stations = line.Trains
                    .SelectMany(t => t.Stops)
                    .GroupBy(s => s.StationCode)
                    .Select(g => new StationOption
                    {
                        Code = g.Key,
                        Name = g.First().StationName
                    })
                    .OrderBy(s => s.Name)
                    .ToList()
            }).ToList();
        }

        public IReadOnlyList<JadwalKrl> Search(string? originCode, string? destinationCode, string? timeFrom, string? timeTo)
        {
            var results = BuildJourneys(originCode, destinationCode);
            var fromSet = TryParseMinutes(timeFrom, out var fromMinutes);
            var toSet = TryParseMinutes(timeTo, out var toMinutes);

            if (fromSet || toSet)
            {
                results = results.Where(r =>
                {
                    var minuteOfDay = ((r.DepartureMinute % (24 * 60)) + (24 * 60)) % (24 * 60);
                    if (fromSet && toSet && fromMinutes > toMinutes)
                    {
                        return minuteOfDay >= fromMinutes || minuteOfDay <= toMinutes;
                    }

                    if (fromSet && minuteOfDay < fromMinutes)
                    {
                        return false;
                    }

                    if (toSet && minuteOfDay > toMinutes)
                    {
                        return false;
                    }

                    return true;
                }).ToList();
            }

            return results
                .OrderBy(r => r.DepartureMinute)
                .ThenBy(r => r.LineName)
                .ToList();
        }

        public JadwalKrl? GetLastTrainOption(string? originCode, string? destinationCode)
        {
            return BuildJourneys(originCode, destinationCode)
                .OrderByDescending(r => r.DepartureMinute)
                .ThenByDescending(r => r.TrainNumber)
                .FirstOrDefault();
        }

        private List<JadwalKrl> BuildJourneys(string? originCode, string? destinationCode)
        {
            if (string.IsNullOrWhiteSpace(originCode) || string.IsNullOrWhiteSpace(destinationCode))
            {
                return new List<JadwalKrl>();
            }

            if (string.Equals(originCode, destinationCode, StringComparison.OrdinalIgnoreCase))
            {
                return new List<JadwalKrl>();
            }

            var items = new List<JadwalKrl>();

            foreach (var line in _lines)
            {
                foreach (var train in line.Trains)
                {
                    var originIndex = train.Stops.FindIndex(s => string.Equals(s.StationCode, originCode, StringComparison.OrdinalIgnoreCase));
                    var destinationIndex = train.Stops.FindIndex(s => string.Equals(s.StationCode, destinationCode, StringComparison.OrdinalIgnoreCase));

                    if (originIndex < 0 || destinationIndex < 0 || originIndex >= destinationIndex)
                    {
                        continue;
                    }

                    var origin = train.Stops[originIndex];
                    var destination = train.Stops[destinationIndex];
                    var previous = destinationIndex > 0 ? train.Stops[destinationIndex - 1] : null;
                    var departure = origin.Departure;
                    var arrival = destination.Arrival;

                    if (string.IsNullOrWhiteSpace(departure) || string.IsNullOrWhiteSpace(arrival))
                    {
                        continue;
                    }

                    var departureMinute = origin.DepartureMinute >= 0 ? origin.DepartureMinute : ParseMinutesOrZero(departure);
                    var arrivalMinute = destination.ArrivalMinute >= 0 ? destination.ArrivalMinute : ParseMinutesOrZero(arrival);
                    var duration = CalculateDurationMinutes(departure, arrival);
                    items.Add(new JadwalKrl
                    {
                        LineId = line.LineId,
                        LineName = line.LineName,
                        LineColor = line.LineColor,
                        TrainNumber = train.TrainNumber,
                        Relation = $"{origin.StationName} ke {destination.StationName}",
                        OriginCode = origin.StationCode,
                        OriginName = origin.StationName,
                        DestinationCode = destination.StationCode,
                        DestinationName = destination.StationName,
                        DepartureTime = departure,
                        ArrivalTime = arrival,
                        PlatformDeadlineTime = AddMinutes(departure, -10),
                        DepartureMinute = departureMinute,
                        ArrivalMinute = arrivalMinute,
                        DurationMinutes = duration,
                        DurationText = FormatDuration(duration),
                        RecommendedCarriage = destination.RecommendedCarriage,
                        DestinationIsTransitHub = destination.IsTransitHub,
                        PreviousStationName = previous?.StationName ?? string.Empty,
                        PreviousStationTime = previous?.Arrival ?? string.Empty
                    });
                }
            }

            return items;
        }

        private static int CalculateDurationMinutes(string departure, string arrival)
        {
            var dep = ParseMinutesOrZero(departure);
            var arr = ParseMinutesOrZero(arrival);
            var diff = arr - dep;
            if (diff < 0)
            {
                diff += 24 * 60;
            }

            return diff;
        }

        private static string AddMinutes(string time, int deltaMinutes)
        {
            var baseMinutes = ParseMinutesOrZero(time);
            var value = ((baseMinutes + deltaMinutes) % (24 * 60) + (24 * 60)) % (24 * 60);
            var h = value / 60;
            var m = value % 60;
            return $"{h:D2}:{m:D2}";
        }
        private static bool TryParseMinutes(string? value, out int minutes)
        {
            minutes = 0;
            if (string.IsNullOrWhiteSpace(value))
            {
                return false;
            }

            var parts = value.Trim().Split(':');
            if (parts.Length != 2)
            {
                return false;
            }

            if (!int.TryParse(parts[0], out var hours) || !int.TryParse(parts[1], out var mins))
            {
                return false;
            }

            if (hours < 0 || hours > 23 || mins < 0 || mins > 59)
            {
                return false;
            }

            minutes = (hours * 60) + mins;
            return true;
        }

        private static int ParseMinutesOrZero(string? value)
        {
            return TryParseMinutes(value, out var minutes) ? minutes : 0;
        }

        private static string FormatDuration(int minutes)
        {
            if (minutes <= 0)
            {
                return "-";
            }

            var hours = minutes / 60;
            var mins = minutes % 60;
            if (hours == 0)
            {
                return $"{mins} mnt";
            }

            if (mins == 0)
            {
                return $"{hours} j";
            }

            return $"{hours} j {mins} mnt";
        }
    }
}
