using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace FoodPickUpSystem.Pages.CommonPages
{
    public partial class SignUpPage : Page
    {
        public SignUpPage()
        {
            InitializeComponent();
        }

        private void SignUpButton_Click(object sender, RoutedEventArgs e)
        {
            string fullName = FullNameTextBox.Text.Trim();
            string email = EmailTextBox.Text.Trim();
            string password = PasswordBox.Password;
            string confirmPassword = ConfirmPasswordBox.Password;

            if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirmPassword))
            {
                MessageBox.Show("Please fill in all fields.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Passwords do not match.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // TODO: Add your sign-up logic here (e.g., save user info, navigate)
            MessageBox.Show($"Signing up {fullName} with email {email}.", "Sign Up", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void LoginLink_Click(object sender, MouseButtonEventArgs e)
        {
            // TODO: Navigate back to Login page
            MessageBox.Show("Navigate to Login page.", "Login", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
