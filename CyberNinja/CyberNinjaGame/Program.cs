using System;
using System.Windows.Forms;
using CyberNinjaGame.View;

namespace CyberNinjaGame
{
    static class Program
    {
    
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
