using System.Windows;
using FoodPickUpSystem.Pages.CommonPages;

namespace FoodPickUpSystem
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            var login = new MainWindow();
            System.Windows.Application.Current.MainWindow = login;
            login.Show();
        }
    }
}
