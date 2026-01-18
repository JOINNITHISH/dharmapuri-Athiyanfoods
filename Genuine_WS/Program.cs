using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Genuine_WS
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
            if (dbfunction.Login_Setup == "1")
            {
                Application.Run(new Common.Login1());
            }
            else
            {
                Application.Run(new MainMenu());
            }
        }
    }
}
