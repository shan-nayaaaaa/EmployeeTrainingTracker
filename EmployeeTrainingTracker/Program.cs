using TrainingTrackerBusinessLayer;
using TrainingTrackerDataLayer.Json;
using TrainingTrackerDataLayer.Models;
using TrainingTrackerDataLayer.Repositories;

namespace EmployeeTrainingTracker
{
    internal class Program
    {
        private static TraineeService _traineeService = null!;
        private static TrainingService _trainingService = null!;
        private static TrainingStatusService _statusService = null!;
        private static TrackerFileService _fileService = null!;
        private static AuthService _authService = null!;

        // ---------------- Login ----------------
        // Same flow as before: 3 attempts, returns true when the login works.
        static bool Login()
        {
            int attempts = 3;

            while (attempts > 0)
            {
                Console.WriteLine("----------------------------------");
                Console.WriteLine("       EMPLOYEE TRAINING TRACKER  ");
                Console.WriteLine("----------------------------------");

                Console.Write("Enter Username: ");
                string username = Console.ReadLine() ?? "";

                Console.Write("Enter Password: ");
                string password = ReadPassword();

                if (_authService.Login(username, password))
                {
                    Console.WriteLine("----------------------------------");
                    Console.WriteLine("       LOGIN SUCCESSFUL!");
                    Console.WriteLine("----------------------------------");
                    return true;
                }

                attempts--;
                Console.WriteLine("----------------------------------");
                Console.WriteLine("Invalid username or password!");
                Console.WriteLine($"Remaining attempts: {attempts}");
                Console.WriteLine("----------------------------------");
            }

            Console.WriteLine("Maximum login attempts reached.");
            Console.WriteLine("Exiting program...");
            return false;
        }

        // Shows * while typing. Falls back to a normal read if input is redirected.
        private static string ReadPassword()
        {
            if (Console.IsInputRedirected)
                return Console.ReadLine() ?? "";

            var password = new System.Text.StringBuilder();
            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(intercept: true);
                if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    return password.ToString();
                }
                if (key.Key == ConsoleKey.Backspace)
                {
                    if (password.Length > 0)
                    {
                        password.Length--;
                        Console.Write("\b \b");
                    }
                }
                else if (!char.IsControl(key.KeyChar))
                {
                    password.Append(key.KeyChar);
                    Console.Write('*');
                }
            }
        }

        static void Main(string[] args)
        {
            // Build the layers from the bottom up: Data Layer -> Business Layer -> Console
            var traineeRepo = new TraineeRepository();
            var trainingRepo = new TrainingRepository();
            var statusRepo = new TrainingStatusRepository();

            _traineeService = new TraineeService(traineeRepo, statusRepo);
            _trainingService = new TrainingService(trainingRepo, statusRepo);
            _statusService = new TrainingStatusService(traineeRepo, trainingRepo, statusRepo);
            _fileService = new TrackerFileService(traineeRepo, trainingRepo, statusRepo, new JsonDataStore());

            _authService = new AuthService(new JsonUserStore());

            // LOGIN FIRST - the main menu only appears after a successful login
            if (!Login())
            {
                return;
            }

            LoadSavedData();

            int choice = 0;
            while (choice != 4)
            {
                Console.WriteLine("----------------------------------");
                Console.WriteLine("|    Employee Training Tracker    |");
                Console.WriteLine("----------------------------------");
                Console.WriteLine("Please Choose a Task to Perform (1-4): ");
                Console.WriteLine("(1) Trainees");
                Console.WriteLine("(2) Trainings");
                Console.WriteLine("(3) Training Status");
                Console.WriteLine("(4) Exit");
                Console.WriteLine("----------------------------------");

                choice = ReadChoice();

                switch (choice)
                {
                    case 1: TraineeTab(); break;
                    case 2: TrainingTab(); break;
                    case 3: TrainingStatusTab(); break;
                    case 4: break;
                    default: Console.WriteLine("Invalid choice. Please try again."); break;
                }
            }

            Console.WriteLine("Thank you for using the Employee Training Tracker!");
        }

        // ---------------- JSON load / save ----------------
        private static void LoadSavedData()
        {
            string path = _fileService.DefaultFilePath;
            if (!_fileService.FileExists(path)) return;

            try
            {
                _fileService.Open(path);
                Console.WriteLine($"Loaded saved data from: {path}");
            }
            catch (BusinessRuleException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        // Called after every successful add so nothing is lost when the program closes.
        private static void SaveData()
        {
            try
            {
                _fileService.Save(_fileService.DefaultFilePath);
            }
            catch (BusinessRuleException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        // ---------------- Trainees ----------------
        private static void TraineeTab()
        {
            bool open = true;
            while (open)
            {
                Console.WriteLine("------------------------------------------------------------------");
                Console.WriteLine("   Welcome to Trainees Tab! Please Choose Task to Perform (1-3)   ");
                Console.WriteLine("(1) Create New Trainee");
                Console.WriteLine("(2) View Trainee List");
                Console.WriteLine("(3) Exit");
                Console.WriteLine("------------------------------------------------------------------");

                switch (ReadChoice())
                {
                    case 1:
                        Console.Write("Enter Trainee's Name: ");
                        string? name = Console.ReadLine();
                        Console.Write("Enter Trainee's Position: ");
                        string? position = Console.ReadLine();

                        try
                        {
                            Trainee t = _traineeService.AddTrainee(name, position);
                            SaveData();
                            Console.WriteLine($"'{t.Name}' in '{t.Position}' is Successfully added to the Trainee List.");
                            Console.WriteLine("---------------------------");
                            Console.WriteLine("   Updated Trainee List   ");
                            Console.WriteLine("---------------------------");
                            PrintTrainees();
                        }
                        catch (BusinessRuleException ex)
                        {
                            Console.WriteLine($"Error: {ex.Message}");
                        }

                        if (!AskGoBack("Trainee Tab"))
                        {
                            Console.WriteLine("Thank you for using the Trainee Tab!");
                            open = false;
                        }
                        break;

                    case 2:
                        Console.WriteLine("---------------------------");
                        Console.WriteLine("|   Viewing Trainee List   |");
                        Console.WriteLine("---------------------------");
                        PrintTrainees();
                        break;

                    case 3:
                        Console.WriteLine("Thank you for using the Trainee Tab!");
                        open = false;
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
        }

        private static void PrintTrainees()
        {
            var list = _traineeService.GetAllTrainees();
            if (list.Count == 0)
            {
                Console.WriteLine("No trainees found.");
                return;
            }
            foreach (Trainee t in list)
                Console.WriteLine($"Name: {t.Name}, Position: {t.Position}");
        }

        // ---------------- Trainings ----------------
        private static void TrainingTab()
        {
            bool open = true;
            while (open)
            {
                Console.WriteLine("------------------------------------------------------------------");
                Console.WriteLine("   Welcome to Training Tab! Please Choose Task to Perform (1-3)   ");
                Console.WriteLine("(1) Create New Training");
                Console.WriteLine("(2) View Training");
                Console.WriteLine("(3) Exit");
                Console.WriteLine("------------------------------------------------------------------");

                switch (ReadChoice())
                {
                    case 1:
                        Console.Write("Enter Training Name: ");
                        string? name = Console.ReadLine();
                        Console.Write("Enter Date (MM/DD/YYYY): ");
                        string? date = Console.ReadLine();

                        try
                        {
                            Training t = _trainingService.AddTraining(name, date);
                            SaveData();
                            Console.WriteLine($"'{t.Name}' on '{t.Date:MM/dd/yyyy}' is Successfully added to the Training List.");
                            Console.WriteLine("---------------------------");
                            Console.WriteLine("   Updated Training List   ");
                            Console.WriteLine("---------------------------");
                            PrintTrainings();
                        }
                        catch (BusinessRuleException ex)
                        {
                            Console.WriteLine($"Error: {ex.Message}");
                        }

                        if (!AskGoBack("Training Tab"))
                        {
                            Console.WriteLine("Thank you for using the Training Tab!");
                            open = false;
                        }
                        break;

                    case 2:
                        Console.WriteLine("---------------------------");
                        Console.WriteLine("|   Viewing Training List   |");
                        Console.WriteLine("---------------------------");
                        PrintTrainings();
                        break;

                    case 3:
                        Console.WriteLine("Thank you for using the Training Tab!");
                        open = false;
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
        }

        private static void PrintTrainings()
        {
            var list = _trainingService.GetAllTrainings();
            if (list.Count == 0)
            {
                Console.WriteLine("No trainings found.");
                return;
            }
            foreach (Training t in list)
                Console.WriteLine($"Training: {t.Name} (Date: {t.Date:MM/dd/yyyy})");
        }

        // ---------------- Training Status ----------------
        private static void TrainingStatusTab()
        {
            bool open = true;
            while (open)
            {
                Console.WriteLine("-------------------------------------------------------------------------");
                Console.WriteLine("   Welcome to Training Status Tab! Please Choose Task to Perform (1-3)   ");
                Console.WriteLine("(1) Create New Training Status");
                Console.WriteLine("(2) View Training Status");
                Console.WriteLine("(3) Exit");
                Console.WriteLine("-------------------------------------------------------------------------");

                switch (ReadChoice())
                {
                    case 1:
                        Console.Write("Enter Trainee's Name: ");
                        string? trainee = Console.ReadLine();
                        Console.Write("Enter Training Name: ");
                        string? training = Console.ReadLine();
                        Console.Write("Enter Training Status (Not Started / In Progress / Completed): ");
                        string? status = Console.ReadLine();

                        try
                        {
                            TrainingStatusView s = _statusService.AddStatus(trainee, training, status);
                            SaveData();
                            Console.WriteLine($"'{s.TraineeName}' in '{s.TrainingName}' ('{s.Status.ToDisplayText()}') is Successfully added to Training Status List.");
                            Console.WriteLine("----------------------------------");
                            Console.WriteLine("   Updated Training Status List   ");
                            Console.WriteLine("----------------------------------");
                            PrintStatuses();
                        }
                        catch (BusinessRuleException ex)
                        {
                            Console.WriteLine($"Error: {ex.Message}");
                        }

                        if (!AskGoBack("Training Status Tab"))
                        {
                            Console.WriteLine("Thank you for using the Training Status Tab!");
                            open = false;
                        }
                        break;

                    case 2:
                        Console.WriteLine("------------------------------");
                        Console.WriteLine("|   Viewing Training Status   |");
                        Console.WriteLine("------------------------------");
                        PrintStatuses();
                        break;

                    case 3:
                        Console.WriteLine("Thank you for using the Training Status Tab!");
                        open = false;
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
        }

        private static void PrintStatuses()
        {
            var list = _statusService.GetAllStatuses();
            if (list.Count == 0)
            {
                Console.WriteLine("No training status found.");
                return;
            }
            foreach (TrainingStatusView s in list)
                Console.WriteLine($"Trainee: {s.TraineeName}, Training: {s.TrainingName}, Status: {s.Status.ToDisplayText()}");
        }

        // ---------------- Helpers ----------------

        // Returns 0 for non-numeric input instead of crashing
        private static int ReadChoice()
        {
            Console.Write("Enter your choice: ");
            return int.TryParse(Console.ReadLine(), out int choice) ? choice : 0;
        }

        private static bool AskGoBack(string tabName)
        {
            while (true)
            {
                Console.Write($"Do you want to go back to {tabName}? (yes/no): ");
                string answer = (Console.ReadLine() ?? "").Trim().ToLower();

                if (answer == "yes" || answer == "y") return true;
                if (answer == "no" || answer == "n") return false;

                Console.WriteLine("Please type 'yes' or 'no'.");
            }
        }
    }
}
