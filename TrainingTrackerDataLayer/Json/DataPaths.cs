namespace TrainingTrackerDataLayer.Json
{
    public static class DataPaths
    {
        // One shared file so the console app and the Forms app see the same data.
        // Windows: C:\Users\<you>\AppData\Roaming\EmployeeTrainingTracker\trainingtracker.json
        public static string DefaultFile => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "EmployeeTrainingTracker",
            "trainingtracker.json");

        // Login accounts live next to it.
        public static string UsersFile => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "EmployeeTrainingTracker",
            "users.json");
    }
}
