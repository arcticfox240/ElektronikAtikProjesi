using System;
using System.Windows.Forms;

namespace ElektronikAtikProjesi.Uygulama
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}
