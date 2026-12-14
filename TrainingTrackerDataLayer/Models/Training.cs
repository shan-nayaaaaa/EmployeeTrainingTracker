using System.ComponentModel;

namespace TrainingTrackerDataLayer.Models
{
    public class Training
    {
        [Browsable(false)]
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime Date { get; set; }
    }
}
