namespace TrainingTrackerDataLayer.Models
{
    // Everything that gets saved into the JSON file.
    public class TrackerData
    {
        public List<Trainee> Trainees { get; set; } = new();
        public List<Training> Trainings { get; set; } = new();
        public List<TrainingStatus> Statuses { get; set; } = new();
    }
}
