using TrainingTrackerBusinessLayer;
using TrainingTrackerDataLayer.Json;

namespace FormsTrainingTracker
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // LOGIN FIRST - the main window only opens after a successful login
            var authService = new AuthService(new JsonUserStore());
            using (var login = new frmLogin(authService))
            {
                if (login.ShowDialog() != DialogResult.OK)
                    return;
            }

            Application.Run(new frmMain());
        }
    }
}