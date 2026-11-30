using System;
using System.Windows.Forms;
using BusinessLogic;

namespace UI
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                SchemaInitializer.EnsureSchema(AppServices.ConnectionString);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Database schema check warning: " + ex.Message,
                    "Database Check",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            Application.Run(new NewLogin());
        }
    }
}