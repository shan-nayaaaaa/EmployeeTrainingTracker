using System.Text.Json;
using TrainingTrackerDataLayer.Models;

namespace TrainingTrackerDataLayer.Json
{
    // Reads and writes the list of login accounts (users.json).
    public class JsonUserStore
    {
        private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };
        private readonly string _path;

        public JsonUserStore(string? path = null)
        {
            _path = path ?? DataPaths.UsersFile;
        }

        public bool Exists() => File.Exists(_path);

        public List<User> Load()
        {
            if (!File.Exists(_path)) return new List<User>();
            return JsonSerializer.Deserialize<List<User>>(File.ReadAllText(_path), Options) ?? new List<User>();
        }

        public void Save(List<User> users)
        {
            string? folder = Path.GetDirectoryName(_path);
            if (!string.IsNullOrEmpty(folder))
                Directory.CreateDirectory(folder);

            File.WriteAllText(_path, JsonSerializer.Serialize(users, Options));
        }
    }
}
