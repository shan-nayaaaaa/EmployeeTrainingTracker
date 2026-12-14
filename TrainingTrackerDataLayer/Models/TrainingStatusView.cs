using System.ComponentModel;

namespace TrainingTrackerDataLayer.Models
{
    // A display-friendly row: names instead of ids. This is what the grid shows.
    public class TrainingStatusView
    {
        [Browsable(false)] public int Id { get; set; }
        [Browsable(false)] public int TraineeId { get; set; }
        [Browsable(false)] public int TrainingId { get; set; }

        [DisplayName("Trainee")]
        public string TraineeName { get; set; } = string.Empty;

        [DisplayName("Training")]
        public string TrainingName { get; set; } = string.Empty;

        [Browsable(false)]
        public TrainingStatusType Status { get; set; }

        [DisplayName("Status")]
        public string StatusText => Status.ToDisplayText();
    }
}
