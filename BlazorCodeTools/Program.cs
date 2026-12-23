using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace BlazorCodeTools
{
    static class Program
    {
        [DllImport("kernel32.dll")]
        private static extern bool AttachConsole(int processId);

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static int Main(string[] args)
        {
            if (args.Length > 0 && (args[0] == "--version" || args[0] == "-v"))
            {
                // A WinExe has no console of its own: attach to the one it was started from, if any, to print.
                AttachConsole(-1);
                Console.WriteLine("BlazorCodeTools " + Version());
                return 0;
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmMain());
            return 0;
        }

        /// <summary>The version set in Properties\AssemblyInfo.cs (AssemblyInformationalVersion).</summary>
        public static string Version()
        {
            object[] attrs = typeof(Program).Assembly.GetCustomAttributes(typeof(AssemblyInformationalVersionAttribute), false);
            if (attrs.Length > 0) return ((AssemblyInformationalVersionAttribute)attrs[0]).InformationalVersion;
            return typeof(Program).Assembly.GetName().Version.ToString(3);
        }
    }
}
