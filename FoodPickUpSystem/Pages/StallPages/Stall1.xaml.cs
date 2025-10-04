using System;
using System.Collections.Generic;
using System.Linq;
using FoodPickUpSystem.Models;
using System.Windows;
using FoodPickUpSystem.Pages.CommonPages;

namespace FoodPickUpSystem.Pages.StallPages
{
    public partial class Stall1 : Window
    {
        public static List<CartItem> Cart = new List<CartItem>();

        public Stall1()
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


        private void AddAdoboToCart_Click(object sender, RoutedEventArgs e) => AddToCart(DishName_Adobo.Text, DishPrice_Adobo.Text, "/Images/Adobo.jpg");
        private void AddMenudoToCart_Click(object sender, RoutedEventArgs e) => AddToCart(DishName_Menudo.Text, DishPrice_Menudo.Text, "/Images/Menudo.jpg");
        private void AddCalderetaToCart_Click(object sender, RoutedEventArgs e) => AddToCart(DishName_Caldereta.Text, DishPrice_Caldereta.Text, "/Images/Caldereta.jpg");
        private void AddBihonToCart_Click(object sender, RoutedEventArgs e) => AddToCart(DishName_Bihon.Text, DishPrice_Bihon.Text, "/Images/Bihon.jpg");
        private void AddSisigToCart_Click(object sender, RoutedEventArgs e) => AddToCart(DishName_Sisig.Text, DishPrice_Sisig.Text, "/Images/Sisig.jpg");
        private void AddAfritadaToCart_Click(object sender, RoutedEventArgs e) => AddToCart(DishName_Afritada.Text, DishPrice_Afritada.Text, "/Images/Afritada.jpg");
        private void AddCurryToCart_Click(object sender, RoutedEventArgs e) => AddToCart(DishName_Curry.Text, DishPrice_Curry.Text, "/Images/Curry.jpg");
        private void AddBicolToCart_Click(object sender, RoutedEventArgs e) => AddToCart(DishName_Bicol.Text, DishPrice_Bicol.Text, "/Images/Bicol.jpg");

        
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
