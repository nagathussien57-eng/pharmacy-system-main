using oop_project.Sales;
using System;
using System.Windows.Forms;

namespace pharmacy_system 
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            //  فورم سيبدأ به البرنامج أولا
            Application.Run(new SalesForm());
        }
    }
}