using System.Text.Json;
using TrainingTrackerDataLayer.Interfaces;
using TrainingTrackerDataLayer.Json;
using TrainingTrackerDataLayer.Models;

namespace TrainingTrackerBusinessLayer
{
    // Moves data between the in-memory lists and the JSON file.
    public class TrackerFileService
    {
        private readonly ITraineeRepository _trainees;
        private readonly ITrainingRepository _trainings;
        private readonly ITrainingStatusRepository _statuses;
        private readonly JsonDataStore _store;

        public TrackerFileService(
            ITraineeRepository trainees,
            ITrainingRepository trainings,
            ITrainingStatusRepository statuses,
            JsonDataStore store)
        {
            _trainees = trainees;
            _trainings = trainings;
            _statuses = statuses;
            _store = store;
        }

        public string DefaultFilePath => DataPaths.DefaultFile;

        public bool FileExists(string path) => File.Exists(path);

        public void Save(string path)
        {
            var data = new TrackerData
            {
                Trainees = _trainees.GetAll().ToList(),
                Trainings = _trainings.GetAll().ToList(),
                Statuses = _statuses.GetAll().ToList()
            };

            try
            {
                _store.Save(path, data);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                throw new BusinessRuleException($"Could not save the file. {ex.Message}");
            }
        }

        public void Open(string path)
        {
            TrackerData data;
            try
            {
                data = _store.Load(path);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
            {
                throw new BusinessRuleException($"Could not open the file. {ex.Message}");
            }

            _trainees.ReplaceAll(data.Trainees);
            _trainings.ReplaceAll(data.Trainings);
            _statuses.ReplaceAll(data.Statuses);
        }

        public void Clear()
        {
            _trainees.ReplaceAll(new List<Trainee>());
            _trainings.ReplaceAll(new List<Training>());
            _statuses.ReplaceAll(new List<TrainingStatus>());
        }
    }
}
