using System;
using System.Windows.Forms;

namespace POS
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LogInFrm()); // <-- start with your login form
        }
    }
}
