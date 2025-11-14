using System;
using System.Linq;
using System.Windows;
using FoodPickUpSystem.Models;
using FoodPickUpSystem.Pages.CommonPages;
using MySql.Data.MySqlClient;

namespace FoodPickUpSystem.Pages.StallPages
{
    public partial class Stall3 : Window
    {
        public Stall3()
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
                string query = "SELECT stall_name FROM Stalls WHERE stall_number = 3";
                using var cmd = new MySqlCommand(query, conn);
                var result = cmd.ExecuteScalar();
                StallTitle.Text = result?.ToString()?.ToUpper() + " MENU" ?? "STALL 3 MENU";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading stall name: {ex.Message}", "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
                StallTitle.Text = "STALL 3 MENU";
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

        private void AddCaramelToCart_Click(object sender, RoutedEventArgs e) => AddToCart(DishName_Caramel.Text, DishPrice_Caramel.Text, "/Images/Caramel.png");
        private void AddSpanishToCart_Click(object sender, RoutedEventArgs e) => AddToCart(DishName_Spanish.Text, DishPrice_Spanish.Text, "/Images/Spanish.png");
        private void AddMatchaToCart_Click(object sender, RoutedEventArgs e) => AddToCart(DishName_Matcha.Text, DishPrice_Matcha.Text, "/Images/Matcha.png");
        private void AddWhiteToCart_Click(object sender, RoutedEventArgs e) => AddToCart(DishName_White.Text, DishPrice_White.Text, "/Images/White.png");
        private void AddAmericanoToCart_Click(object sender, RoutedEventArgs e) => AddToCart(DishName_Americano.Text, DishPrice_Americano.Text, "/Images/Americano.png");
        private void AddMochaToCart_Click(object sender, RoutedEventArgs e) => AddToCart(DishName_Mocha.Text, DishPrice_Mocha.Text, "/Images/Mocha.png");
        private void AddHazelnutToCart_Click(object sender, RoutedEventArgs e) => AddToCart(DishName_Hazelnut.Text, DishPrice_Hazelnut.Text, "/Images/Hazelnut.png");
        private void AddVanillaToCart_Click(object sender, RoutedEventArgs e) => AddToCart(DishName_Vanilla.Text, DishPrice_Vanilla.Text, "/Images/Vanilla.png");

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