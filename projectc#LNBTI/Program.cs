using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace projectc_LNBTI
{
    internal static class Program
    {
        internal static string DatabaseConnectionString =>
            Environment.GetEnvironmentVariable("CAFE_FOUR_DB_CONNECTION") ?? string.Empty;

        internal static string LoginLogPath => Path.Combine(Application.StartupPath, "LoginLog.txt");

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}
