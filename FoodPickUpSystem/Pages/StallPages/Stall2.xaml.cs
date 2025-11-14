using System;
using System.Linq;
using System.Windows;
using FoodPickUpSystem.Models;
using FoodPickUpSystem.Pages.CommonPages;
using MySql.Data.MySqlClient;

namespace FoodPickUpSystem.Pages.StallPages
{
    public partial class Stall2 : Window
    {
        public Stall2()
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
                string query = "SELECT stall_name FROM Stalls WHERE stall_number = 2";
                using var cmd = new MySqlCommand(query, conn);
                var result = cmd.ExecuteScalar();
                StallTitle.Text = result?.ToString()?.ToUpper() + " MENU" ?? "STALL 2 MENU";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading stall name: {ex.Message}", "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
                StallTitle.Text = "STALL 2 MENU";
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

        private void AddHamSandwichToCart_Click(object sender, RoutedEventArgs e) => AddToCart(DishName_HamSandwich.Text, DishPrice_HamSandwich.Text, "/Images/HamSandwich.png");
        private void AddHotdogSpecialToCart_Click(object sender, RoutedEventArgs e) => AddToCart(DishName_HotdogSpecial.Text, DishPrice_HotdogSpecial.Text, "/Images/HotdogSpecial.png");
        private void AddBurgerCheeseToCart_Click(object sender, RoutedEventArgs e) => AddToCart(DishName_BurgerCheese.Text, DishPrice_BurgerCheese.Text, "/Images/BurgerCheese.png");
        private void AddHotdogStickToCart_Click(object sender, RoutedEventArgs e) => AddToCart(DishName_HotdogStick.Text, DishPrice_HotdogStick.Text, "/Images/HotdogStick.png");
        private void AddEggSandwichToCart_Click(object sender, RoutedEventArgs e) => AddToCart(DishName_EggSandwich.Text, DishPrice_EggSandwich.Text, "/Images/EggSandwich.png");
        private void AddHotdogHamToCart_Click(object sender, RoutedEventArgs e) => AddToCart(DishName_HotdogHam.Text, DishPrice_HotdogHam.Text, "/Images/HotdogHam.png");
        private void AddBurgerEggToCart_Click(object sender, RoutedEventArgs e) => AddToCart(DishName_BurgerEgg.Text, DishPrice_BurgerEgg.Text, "/Images/BurgerEgg.png");
        private void AddHotdogSandwichToCart_Click(object sender, RoutedEventArgs e) => AddToCart(DishName_HotdogSandwich.Text, DishPrice_HotdogSandwich.Text, "/Images/HotdogSandwich.png");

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

        private void StallTitle_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {

        }
    }
}