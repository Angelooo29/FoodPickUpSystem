using System;
using System.Linq;
using System.Windows;
using FoodPickUpSystem.Models;

namespace FoodPickUpSystem.Pages.CommonPages
{
    public partial class ReceiptPage : Window
    {
        public ReceiptPage(string customerName, string contact, string method, decimal total)
        {
            InitializeComponent();

            CustomerName.Text = $"Customer Name: {customerName}";
            ContactNumber.Text = $"Contact: {contact}";
            PaymentMethodLabel.Text = $"Payment Method: {method}";
            DateLabel.Text = $"Date: {DateTime.Now:yyyy-MM-dd hh:mm tt}";

            ReceiptItems.ItemsSource = CartStorage.Cart.ToList();
            TotalLabel.Text = $"Total: ₱{total:F2}";
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

    }


}
