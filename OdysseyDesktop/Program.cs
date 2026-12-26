using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OdysseyDesktop
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            string projectPath = null;
            if (args.Length == 1) projectPath = args[0];
            else if (args.Length == 2 && args[0] == "--open-project") projectPath = args[1];
            else if (args.Length != 0)
            {
                MessageBox.Show("Usage: OdysseyDesktop.exe [--open-project] <project.odsk>", "Odyssey Desktop", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            using (var window = new OdysseyMainForm())
            {
                window.StartupProjectPath = projectPath;
                Application.Run(window);
            }
        }
    }
}
