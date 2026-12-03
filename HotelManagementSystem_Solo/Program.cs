using HotelManagementSystem_Solo.Data;
using HotelManagementSystem_Solo.Services;

namespace HotelManagementSystem_Solo
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Standard WinForms start-up: sets DPI mode, fonts and visual styles.
            ApplicationConfiguration.Initialize();

            // If anything unexpected goes wrong on a screen (for example the database file
            // is locked by another program), show a friendly message instead of crashing.
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (sender, e) =>
            {
                MessageBox.Show(
                    "Something went wrong and the last action was not completed. Please try again.\n\n" + e.Exception.Message,
                    "Hotel Management System",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            };

            try
            {
                // Creates the database file, the tables and the demo data the first time,
                // and does nothing harmful on every run after that.
                Database.Initialize();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "The hotel database could not be prepared.\n\n" + ex.Message,
                    "Hotel Management System",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            // The user signs in, uses the app, then either signs out and starts again
            // or closes the window, which ends the program.
            while (true)
            {
                using (var loginForm = new LoginForm())
                {
                    // Anything other than OK means the login window was closed without signing in.
                    if (loginForm.ShowDialog() != DialogResult.OK)
                    {
                        return;
                    }
                }

                using (var mainForm = new MainForm())
                {
                    Application.Run(mainForm);
                }

                // Logging out clears the session, so this is how we know to show the
                // login window again. If somebody is still signed in they closed the
                // window with the X button, which ends the program.
                if (Session.IsLoggedIn)
                {
                    return;
                }
            }
        }
    }
}
