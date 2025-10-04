using System;
using System.Collections.Generic;
using System.Linq;
using FoodPickUpSystem.Models;
using System.Windows;
using FoodPickUpSystem.Pages.CommonPages;

namespace FoodPickUpSystem.Pages.StallPages
{
    public partial class Stall8 : Window
    {
        public static List<CartItem> Cart = new List<CartItem>();

        public Stall8()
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
