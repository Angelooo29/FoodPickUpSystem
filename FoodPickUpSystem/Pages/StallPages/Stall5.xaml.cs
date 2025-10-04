using System;
using System.Collections.Generic;
using System.Linq;
using FoodPickUpSystem.Models;
using System.Windows;
using FoodPickUpSystem.Pages.CommonPages;

namespace FoodPickUpSystem.Pages.StallPages
{
    public partial class Stall5 : Window
    {
        public static List<CartItem> Cart = new List<CartItem>();

        public Stall5()
        {
            InitializeComponent();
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

        private void AddHotdogWaffleToCart_Click(object sender, RoutedEventArgs e) => AddToCart(DishName_HotdogWaffle.Text, DishPrice_HotdogWaffle.Text, "/Images/HotdogWaffle.png");
        private void AddCheeseWaffleToCart_Click(object sender, RoutedEventArgs e) => AddToCart(DishName_CheeseWaffle.Text, DishPrice_CheeseWaffle.Text, "/Images/CheeseWaffle.png");
        private void AddChocoWaffleToCart_Click(object sender, RoutedEventArgs e) => AddToCart(DishName_ChocoWaffle.Text, DishPrice_ChocoWaffle.Text, "/Images/ChocoWaffle.png");
        private void AddUbeWaffleToCart_Click(object sender, RoutedEventArgs e) => AddToCart(DishName_UbeWaffle.Text, DishPrice_UbeWaffle.Text, "/Images/UbeWaffle.png");
        private void AddHotCheeseWaffleToCart_Click(object sender, RoutedEventArgs e) => AddToCart(DishName_HotCheeseWaffle.Text, DishPrice_HotCheeseWaffle.Text, "/Images/HotCheeseWaffle.png");
        private void AddChocoChipsToCart_Click(object sender, RoutedEventArgs e) => AddToCart(DishName_ChocoChips.Text, DishPrice_ChocoChips.Text, "/Images/ChocoChips.png");
        private void AddDoubleCheeseToCart_Click(object sender, RoutedEventArgs e) => AddToCart(DishName_DoubleCheese.Text, DishPrice_DoubleCheese.Text, "/Images/DoubleCheese.png");
        private void AddJumboHotdogToCart_Click(object sender, RoutedEventArgs e) => AddToCart(DishName_JumboHotdog.Text, DishPrice_JumboHotdog.Text, "/Images/JumboHotdog.png");

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            CartPage cartPage = new CartPage();
            cartPage.Show();
            this.Hide(); 
        }

        private void Home_Click(object sender, RoutedEventArgs e)
        {
            MainWindow main = new MainWindow();
            main.Show();
            this.Close();
        }

        private void GoToCart_Click(object sender, RoutedEventArgs e)
        {
            CartPage cartPage = new CartPage();
            cartPage.Show();
            this.Close();
        }
    }

    
}
