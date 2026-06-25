using System;
using System.Windows.Forms;

namespace QLD_WinForms
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new QLD_LoginForm());
        }
    }
}