using System.ComponentModel;

namespace TrainingTrackerDataLayer.Models
{
    public class Trainee
    {
        [Browsable(false)]   // keeps the Id column out of the DataGridView
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
    }
}
