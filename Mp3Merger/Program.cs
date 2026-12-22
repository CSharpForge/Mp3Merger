using System;
using System.Threading;
using System.Windows.Forms;

namespace Mp3Merger
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Show a message instead of the crash dialog if something unexpected goes wrong.
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += OnThreadException;
            AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;

            Application.Run(new MainForm());
        }

        private static void OnThreadException(object sender, ThreadExceptionEventArgs e)
        {
            ShowUnexpectedError(e.Exception);
        }

        private static void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            ShowUnexpectedError(e.ExceptionObject as Exception);
        }

        private static void ShowUnexpectedError(Exception ex)
        {
            MessageBox.Show(
                "Something went wrong.\n\n" + (ex != null ? ex.Message : "Unknown error."),
                "CSharpForge MP3 Merger", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
