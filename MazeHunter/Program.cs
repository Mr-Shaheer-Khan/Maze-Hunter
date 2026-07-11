using System;
using System.Windows.Forms;
using MazeHunter.UI;

namespace MazeHunter
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            SplashScreenForm splash = new SplashScreenForm();
            splash.Show();

            Application.Run(new AppContext());
        }
    }

    public class AppContext : ApplicationContext
    {
        public AppContext()
        {
            // App stays alive until Application.Exit() is called
        }
    }
}
