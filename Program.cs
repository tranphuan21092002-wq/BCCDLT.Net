using ATM_Simulation.GUI.Forms;
using ATM_Simulation.GUI.Forms;
using System;
using System.Windows.Forms;

namespace ATM_Simulation
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FrmDangNhap());
        }
    }
}