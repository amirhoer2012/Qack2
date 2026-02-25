using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Qack2
{
    internal static class Program
    {
        private static Mutex _mutex;

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            try
            {
                if (!IsRunningAsAdministrator())
                {
                    var startInfo = new ProcessStartInfo
                    {
                        UseShellExecute = true,
                        WorkingDirectory = Environment.CurrentDirectory,
                        FileName = Process.GetCurrentProcess().MainModule.FileName,
                        Verb = "runas"
                    };

                    try
                    {
                        Process.Start(startInfo);
                        Environment.Exit(0);
                        return;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Failed to restart as admin: {ex.Message}");
                    }
                }

                bool createdNew;
                _mutex = new Mutex(true, "QACK", out createdNew);

                if (!createdNew)
                {
                    ActivateExistingInstance();
                    return;
                }


                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new BaseForm());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private static bool IsRunningAsAdministrator()
        {
            var identity = WindowsIdentity.GetCurrent();
            var principal = new WindowsPrincipal(identity);
            return principal.IsInRole(WindowsBuiltInRole.Administrator);
        }

        private static void ActivateExistingInstance()
        {
            var current = Process.GetCurrentProcess();

            var running = Process.GetProcessesByName(current.ProcessName)
                                 .FirstOrDefault(p => p.Id != current.Id);

            if (running == null)
                return;

            IntPtr hWnd = running.MainWindowHandle;

            if (hWnd == IntPtr.Zero)
                return;

            // Restore if minimized
            ShowWindow(hWnd, SW_RESTORE);

            // Bring to front
            SetForegroundWindow(hWnd);
        }

        private const int SW_RESTORE = 9;

        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

    }
}
