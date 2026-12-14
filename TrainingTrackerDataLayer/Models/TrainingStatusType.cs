namespace TrainingTrackerDataLayer.Models
{
    public enum TrainingStatusType
    {
        NotStarted = 1,
        InProgress = 2,
        Completed = 3
    }

    public static class TrainingStatusTypeExtensions
    {
        // "NotStarted" -> "Not Started" for screens and console output
        public static string ToDisplayText(this TrainingStatusType status) => status switch
        {
            TrainingStatusType.NotStarted => "Not Started",
            TrainingStatusType.InProgress => "In Progress",
            TrainingStatusType.Completed => "Completed",
            _ => status.ToString()
        };
    }
}
