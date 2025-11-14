using System;
using System.Linq;
using System.Windows;
using FoodPickUpSystem.Models;
using FoodPickUpSystem.Pages.CommonPages;
using MySql.Data.MySqlClient;

namespace FoodPickUpSystem.Pages.StallPages
{
    public partial class Stall6 : Window
    {
        public Stall6()
        {
            InitializeComponent();
            LoadStallNameFromDatabase();
        }

        private void LoadStallNameFromDatabase()
        {
            string connectionString = "server=localhost;user=root;password=lester123;database=fps_db;";
            using var conn = new MySqlConnection(connectionString);
            try
            {
                conn.Open();
                string query = "SELECT stall_name FROM Stalls WHERE stall_number = 6";
                using var cmd = new MySqlCommand(query, conn);
                var result = cmd.ExecuteScalar();
                StallTitle.Text = result?.ToString()?.ToUpper() + " MENU" ?? "STALL 6 MENU";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading stall name: {ex.Message}", "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
                StallTitle.Text = "STALL 6 MENU";
            }
        }

        private void AddToCart(string dishName, string priceText, string ImagePath)
        {
            if (string.IsNullOrWhiteSpace(dishName) || string.IsNullOrWhiteSpace(priceText))
            {
                MessageBox.Show("Dish name or price is missing.");
                return;
            }

            if (!decimal.TryParse(priceText.Replace("₱", "").Trim(), out decimal price))
            {
                MessageBox.Show("Invalid price format.");
                return;
            }

            var existingItem = CartStorage.Cart.FirstOrDefault(i => i.Name == dishName);

            if (existingItem != null)
            {
                existingItem.Quantity += 1;
            }
            else
            {
                CartStorage.Cart.Add(new CartItem
                {
                    Name = dishName,
                    Price = price,
                    Quantity = 1,
                    ImagePath = ImagePath
                });
            }

            MessageBox.Show($"{dishName} added to cart!");
        }

        private void AddBlueToCart_Click(object sender, RoutedEventArgs e) => AddToCart(DishName_Blue.Text, DishPrice_Blue.Text, "/Images/Blue.png");
        private void AddChocoToCart_Click(object sender, RoutedEventArgs e) => AddToCart(DishName_Choco.Text, DishPrice_Choco.Text, "/Images/Choco.png");
        private void AddCappuccinoToCart_Click(object sender, RoutedEventArgs e) => AddToCart(DishName_Cappuccino.Text, DishPrice_Cappuccino.Text, "/Images/Cappuccino.png");
        private void AddAppleToCart_Click(object sender, RoutedEventArgs e) => AddToCart(DishName_Apple.Text, DishPrice_Apple.Text, "/Images/Apple.png");
        private void AddSeasonToCart_Click(object sender, RoutedEventArgs e) => AddToCart(DishName_Season.Text, DishPrice_Season.Text, "/Images/Season.png");
        private void AddChocoFrappeToCart_Click(object sender, RoutedEventArgs e) => AddToCart(DishName_ChocoFrappe.Text, DishPrice_ChocoFrappe.Text, "/Images/ChocoFrappe.png");
        private void AddCCFrappeToCart_Click(object sender, RoutedEventArgs e) => AddToCart(DishName_CCFrappe.Text, DishPrice_CCFrappe.Text, "/Images/CCFrappe.png");
        private void AddVanillaShakeToCart_Click(object sender, RoutedEventArgs e) => AddToCart(DishName_VanillaShake.Text, DishPrice_VanillaShake.Text, "/Images/VanillaShake.png");

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to close the program?", "Exit Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                App.Current.Shutdown();
            }
        }
        private void MinimizeButton_Click(object sender, RoutedEventArgs e) => this.WindowState = WindowState.Minimized;

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            CartPage cartPage = new CartPage();
            cartPage.Show();
            this.Hide();
        }

        private void BackToMenu_Click(object sender, RoutedEventArgs e)
        {
            MainWindow main = new MainWindow();
            main.Show();
            this.Close();
        }

        private void ViewYourCart_Click(object sender, RoutedEventArgs e)
        {
            CartPage cartPage = new CartPage();
            cartPage.Show();
            this.Close();
        }
    }
}