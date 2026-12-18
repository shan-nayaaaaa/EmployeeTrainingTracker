using TrainingTrackerBusinessLayer;

namespace FormsTrainingTracker
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            AppServices services;
            try
            {
                services = new AppServices();   // connects to SQL Server
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not connect to SQL Server.\n\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // LOGIN FIRST - the main window only opens after a successful login
            using (var login = new frmLogin(services.Auth))
            {
                if (login.ShowDialog() != DialogResult.OK)
                    return;
            }

            Application.Run(new frmMain(services));
        }
    }
}
