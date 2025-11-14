using System;
using System.Linq;
using System.Windows;
using FoodPickUpSystem.Models;
using FoodPickUpSystem.Pages.CommonPages;
using MySql.Data.MySqlClient;

namespace FoodPickUpSystem.Pages.StallPages
{
    public partial class Stall8 : Window
    {
        public Stall8()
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
                string query = "SELECT stall_name FROM Stalls WHERE stall_number = 8";
                using var cmd = new MySqlCommand(query, conn);
                var result = cmd.ExecuteScalar();
                StallTitle.Text = result?.ToString()?.ToUpper() + " MENU" ?? "STALL 8 MENU";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading stall name: {ex.Message}", "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
                StallTitle.Text = "STALL 8 MENU";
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

        private void AddMangoToCart_Click(object sender, RoutedEventArgs e) => AddToCart(DishName_Mango.Text, DishPrice_Mango.Text, "/Images/Mango.1.png");
        private void AddAvocadoToCart_Click(object sender, RoutedEventArgs e) => AddToCart(DishName_Avocado.Text, DishPrice_Avocado.Text, "/Images/Avocado.png");
        private void AddGuyabanoToCart_Click(object sender, RoutedEventArgs e) => AddToCart(DishName_Guyabano.Text, DishPrice_Guyabano.Text, "/Images/Guyabano.png");
        private void AddMelonToCart_Click(object sender, RoutedEventArgs e) => AddToCart(DishName_Melon.Text, DishPrice_Melon.Text, "/Images/Melon.png");
        private void AddBukoToCart_Click(object sender, RoutedEventArgs e) => AddToCart(DishName_Buko.Text, DishPrice_Buko.Text, "/Images/Buko.png");
        private void AddChocoToCart_Click(object sender, RoutedEventArgs e) => AddToCart(DishName_Choco.Text, DishPrice_Choco.Text, "/Images/Choco.png");
        private void AddDurianToCart_Click(object sender, RoutedEventArgs e) => AddToCart(DishName_Durian.Text, DishPrice_Durian.Text, "/Images/Durian.png");
        private void AddBananaToCart_Click(object sender, RoutedEventArgs e) => AddToCart(DishName_Banana.Text, DishPrice_Banana.Text, "/Images/Banana.png");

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