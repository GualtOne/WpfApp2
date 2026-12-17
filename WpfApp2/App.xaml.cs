using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using WpfApp2.Views;

namespace WpfApp2
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            ShutdownMode = ShutdownMode.OnExplicitShutdown;

            while (true)
            {
                var login = new LoginWindow();
                if (login.ShowDialog() != true) break;

                var main = new MainWindow(login.CurrentUser);
                main.ShowDialog();
            }
            Shutdown();
        }
    }
}
