using Drawing_app;
using System;
using System.Windows.Forms;

namespace DrawingProgram
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new DrawingForm());
        }
    }
}