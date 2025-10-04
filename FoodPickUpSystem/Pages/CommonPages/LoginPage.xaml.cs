using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Animation;
using FoodPickUpSystem.Models;
using FoodPickUpSystem.Pages.CommonPages.FoodPickUpSystem.Models;
using static System.Net.Mime.MediaTypeNames;


namespace FoodPickUpSystem.Pages.CommonPages
{
    namespace FoodPickUpSystem.Models
    {
        public static class CurrentUser
        {
            public static string FullName { get; set; }
            public static string Username { get; set; }
        }
    }

    public partial class LoginPage : Window
    {
        private bool isLogin = false;

        public LoginPage()
        {
            InitializeComponent();
        }


        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string username = LoginUsername.Text;
            string password = LoginPassword.Password;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter both username and password.", "Login Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBox.Show($"Welcome, {username}!", "Login Successful", MessageBoxButton.OK, MessageBoxImage.Information);

            MainWindow mainWindow = new MainWindow();
            System.Windows.Application.Current.MainWindow = mainWindow;
            mainWindow.Show();

            this.Close();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void Login_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed && !isLogin)
            {
                var storyboard = (Storyboard)this.Resources["LoginShowAnimation"];
                storyboard.Begin();
                isLogin = true;
            }
        }

        private void SignUp_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed && isLogin)
            {
                var storyboard = (Storyboard)this.Resources["SignUpShowAnimation"];
                storyboard.Begin();
                isLogin = false;
            }
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string fullName = SignUpEmail.Text.Trim(); 
            string username = SignUpUsername.Text.Trim();

            CurrentUser.FullName = fullName;
            CurrentUser.Username = username;

           
            MessageBox.Show($"Registered.\nUsername: {username}");
        }






        private void TextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (sender is TextBox tb && (tb.Text == "Username"))
            {
                tb.Text = "";
            }
        }

        private void TextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (sender is TextBox tb && string.IsNullOrWhiteSpace(tb.Text))
            {
                if (tb.Name.Contains("Username")) tb.Text = "Username";
            }
        }
    }
}
