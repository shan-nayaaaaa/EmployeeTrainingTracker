using System;
using TrainingTrackerBusinessLogic;
using TrainingTrackerDataLogic.Models;
using TrainingTrackerDataLogic.Repositories;

namespace EmployeeTrainingTracker
{
    internal class Program //HELLO
    {
        private static TraineeService _traineeService = null!;
        private static TrainingService _trainingService = null!;
        private static TrainingStatusService _statusService = null!;

        static void Main(string[] args)
        {
            // Build the layers from the bottom up: DLL -> BLL
            var traineeRepo = new TraineeRepository();
            var trainingRepo = new TrainingRepository();
            var statusRepo = new TrainingStatusRepository();

            _traineeService = new TraineeService(traineeRepo);
            _trainingService = new TrainingService(trainingRepo);
            _statusService = new TrainingStatusService(traineeRepo, trainingRepo, statusRepo);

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
                            Console.WriteLine($"'{s.TraineeName}' in '{s.TrainingName}' ('{FormatStatus(s.Status)}') is Successfully added to Training Status List.");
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
                Console.WriteLine($"Trainee: {s.TraineeName}, Training: {s.TrainingName}, Status: {FormatStatus(s.Status)}");
        }

        // ---------------- Helpers ----------------
        private static string FormatStatus(TrainingStatusType status) => status switch
        {
            TrainingStatusType.NotStarted => "Not Started",
            TrainingStatusType.InProgress => "In Progress",
            TrainingStatusType.Completed => "Completed",
            _ => status.ToString()
        };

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