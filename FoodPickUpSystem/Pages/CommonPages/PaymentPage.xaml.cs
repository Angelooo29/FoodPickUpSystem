using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using FoodPickUpSystem.Models;
using FoodPickUpSystem.Pages.CommonPages.FoodPickUpSystem.Models;
using MySql.Data.MySqlClient;

namespace FoodPickUpSystem.Pages.CommonPages
{
    public partial class PaymentPage : Window
    {
        public PaymentPage()
        {
            InitializeComponent();
            LoadTotal();
            LoadUserDetails();
        }

        private void LoadTotal()
        {
            decimal total = CartStorage.Cart.Sum(item => item.Price * item.Quantity);
            TotalAmountLabel.Text = $"₱{total:F2}";
        }

        private void LoadUserDetails()
        {
            string connectionString = "server=localhost;user=root;password=lester123;database=fps_db;";
            using var conn = new MySqlConnection(connectionString);
            try
            {
                conn.Open();
                string query = "SELECT full_name, contact_number FROM users WHERE username = @Username";
                using var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Username", CurrentUser.Username);

                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    NameInput.Text = reader["full_name"].ToString();
                    ContactInput.Text = reader["contact_number"].ToString();

                    NameInput.IsReadOnly = true;
                    ContactInput.IsReadOnly = true;
                }
                else
                {
                    MessageBox.Show("User details not found.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading user details: {ex.Message}", "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void ConfirmPayment_Click(object sender, RoutedEventArgs e)
        {
            string name = NameInput.Text.Trim();
            string contact = ContactInput.Text.Trim();
            string method = (PaymentMethod.SelectedItem as ComboBoxItem)?.Content.ToString();
            string reference = ReferenceInput.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(contact) || string.IsNullOrWhiteSpace(method))
            {
                MessageBox.Show("Please fill in all required fields.");
                return;
            }

            LoadingSpinner.Visibility = Visibility.Visible;
            await Task.Delay(2000);

            decimal total = CartStorage.Cart.Sum(item => item.Price * item.Quantity);
            var purchasedItems = CartStorage.Cart.ToList();

            LoadingSpinner.Visibility = Visibility.Collapsed;
            CartStorage.Cart.Clear();

            ReceiptPage receipt = new ReceiptPage(name, contact, method, total, purchasedItems);
            receipt.Show();
            this.Close();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to close the program?", "Exit Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                App.Current.Shutdown();
            }
        }
        private void MinimizeButton_Click(object sender, RoutedEventArgs e) => this.WindowState = WindowState.Minimized;

        private void BackToMenu_Click(object sender, RoutedEventArgs e)
        {
            MainWindow main = new MainWindow();
            main.Show();
            this.Close();
        }

        private void BackToCart_Click(object sender, RoutedEventArgs e)
        {
            CartPage cartPage = new CartPage();
            cartPage.Show();
            this.Close();
        }

        private void GoToPayment_Click(object sender, RoutedEventArgs e)
        {
            PaymentPage payment = new PaymentPage();
            payment.Show();
            this.Close();
        }
    }
}