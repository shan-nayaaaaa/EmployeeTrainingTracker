namespace TrainingTrackerBusinessLayer
{
    // Counts used by the progress bar at the bottom of the main form.
    public class StatusSummary
    {
        public int Total { get; init; }
        public int NotStarted { get; init; }
        public int InProgress { get; init; }
        public int Completed { get; init; }

        public int CompletionPercent => Total == 0 ? 0 : (int)Math.Round(Completed * 100.0 / Total);
    }
}
