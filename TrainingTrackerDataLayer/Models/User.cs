namespace TrainingTrackerDataLayer.Models
{
    // A login account. The password itself is never stored, only a salted hash.
    public class User
    {
        public string Username { get; set; } = string.Empty;
        public string Salt { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
    }
}
