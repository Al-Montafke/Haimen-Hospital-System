namespace Haimen_Hospital_System
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // A failure on the UI thread shows the "Something went wrong" page instead of the system crash dialog.
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (_, e) => ShowUnhandled(e.Exception);

            Application.Run(new Login());
        }

        private static void ShowUnhandled(Exception ex)
        {
            try
            {
                var dashboard = Dashboard.Current;
                if (dashboard != null && !dashboard.IsDisposed)
                {
                    dashboard.ShowError(new UnexpectedErrorView(ex));
                    return;
                }
                // No dashboard open (Login, Sign up, a dialog): a toast on whichever window is in front
                var form = Form.ActiveForm;
                if (form != null) Toast.Show(form, "Something went wrong: " + ex.Message, isError: true);
            }
            catch
            {
                // Reporting an error must never raise another one
            }
        }
    }
}
