using FoodPickUpSystem.DBConnection;
using FoodPickUpSystem.Models;
using FoodPickUpSystem.Pages.CommonPages.FoodPickUpSystem.Models;
using MySql.Data.MySqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Animation;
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

        private string GenerateUserId()
        {
            string raw = Guid.NewGuid().ToString("N");
            string digitsOnly = new string(raw.Where(char.IsDigit).ToArray());
            return digitsOnly.Length >= 12 ? digitsOnly.Substring(0, 12) : digitsOnly.PadRight(12, '0');
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return BitConverter.ToString(bytes).Replace("-", "").ToLower();
            }
        }


        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string username = LoginUsername.Text.Trim();
            string password = LoginPassword.Password.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter both username and password.", "Login Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string hashedPassword = HashPassword(password);
            string query = "SELECT full_name FROM users WHERE username = @username AND password = @password";

            var db = new DatabaseConnection();
            using (var conn = db.GetConnection())
            {
                conn.Open();
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", hashedPassword);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string fullName = reader["full_name"].ToString();
                            CurrentUser.FullName = fullName;
                            CurrentUser.Username = username;

                            MessageBox.Show($"Welcome, {fullName}!", "Login Successful", MessageBoxButton.OK, MessageBoxImage.Information);

                            MainWindow mainWindow = new MainWindow();
                            System.Windows.Application.Current.MainWindow = mainWindow;
                            mainWindow.Show();
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to close the program?", "Exit Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                App.Current.Shutdown();
            }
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
            string fullName = SignUpFullName.Text.Trim();
            string contact = SignUpContactNumber.Text.Trim();
            string email = SignUpEmailAddress.Text.Trim();
            string username = SignUpUsername.Text.Trim();
            string password = SignUpPassword.Password.Trim();

            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(contact) ||
                string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please fill in all required fields.", "Sign-Up Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string userId = GenerateUserId();
            string hashedPassword = HashPassword(password);

            string query = @"INSERT INTO users (user_id, username, password, full_name, contact_number, email_address)
                     VALUES (@user_id, @username, @password, @full_name, @contact_number, @email_address)";

            var db = new DatabaseConnection();
            using (var conn = db.GetConnection())
            {
                conn.Open();
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@user_id", userId);
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", hashedPassword);
                    cmd.Parameters.AddWithValue("@full_name", fullName);
                    cmd.Parameters.AddWithValue("@contact_number", contact);
                    cmd.Parameters.AddWithValue("@email_address", email);

                    try
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Account created successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error: {ex.Message}", "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void ShowPasswordCheckbox_Checked(object sender, RoutedEventArgs e)
        {
            LoginPasswordVisible.Text = LoginPassword.Password;
            LoginPasswordVisible.Visibility = Visibility.Visible;
            LoginPassword.Visibility = Visibility.Collapsed;
        }

        private void ShowPasswordCheckbox_Unchecked(object sender, RoutedEventArgs e)
        {
            LoginPassword.Password = LoginPasswordVisible.Text;
            LoginPasswordVisible.Visibility = Visibility.Collapsed;
            LoginPassword.Visibility = Visibility.Visible;
        }

        private void LoginPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (ShowPasswordCheckbox.IsChecked == true)
            {
                LoginPasswordVisible.Text = LoginPassword.Password;
            }
        }

        private void LoginPasswordVisible_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (ShowPasswordCheckbox.IsChecked == true)
            {
                LoginPassword.Password = LoginPasswordVisible.Text;
            }
        }

        private void LoginUsername_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                LoginButton_Click(sender, e);
            }
        }

        private void LoginPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                LoginButton_Click(sender, e);
            }
        }

        private void LoginPasswordVisible_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                LoginButton_Click(sender, e);
            }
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
