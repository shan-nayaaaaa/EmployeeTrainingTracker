namespace TrainingTrackerDataLayer.Models
{
    // The "link" record: which trainee is in which training, and how far along they are.
    public class TrainingStatus
    {
        public int Id { get; set; }
        public int TraineeId { get; set; }
        public int TrainingId { get; set; }
        public TrainingStatusType Status { get; set; }
    }
}
