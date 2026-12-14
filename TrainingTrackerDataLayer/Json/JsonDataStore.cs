using System.Text.Json;
using System.Text.Json.Serialization;
using TrainingTrackerDataLayer.Models;

namespace TrainingTrackerDataLayer.Json
{
    // Reads and writes the whole tracker as one JSON file.
    public class JsonDataStore
    {
        private static readonly JsonSerializerOptions Options = new()
        {
            WriteIndented = true,
            Converters = { new JsonStringEnumConverter() }   // saves "InProgress" instead of 2
        };

        public TrackerData Load(string path)
        {
            string json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<TrackerData>(json, Options) ?? new TrackerData();
        }

        public void Save(string path, TrackerData data)
        {
            string? folder = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(folder))
                Directory.CreateDirectory(folder);

            File.WriteAllText(path, JsonSerializer.Serialize(data, Options));
        }
    }
}
