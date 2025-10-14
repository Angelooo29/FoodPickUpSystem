using System;
using System.Linq;
using System.Windows;
using FoodPickUpSystem.Models;

namespace FoodPickUpSystem.Pages.CommonPages
{
    public partial class ReceiptPage : Window
    {
        public ReceiptPage(string customerName, string contact, string method, decimal total, List<CartItem> purchasedItems)
        {
            InitializeComponent();

            CustomerName.Text = $"Customer Name: {customerName}";
            ContactNumber.Text = $"Contact: {contact}";
            PaymentMethodLabel.Text = $"Payment Method: {method}";
            DateLabel.Text = $"Date: {DateTime.Now:yyyy-MM-dd hh:mm tt}";

            ReceiptItems.ItemsSource = purchasedItems;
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

        private void BackToHome_Click(object sender, RoutedEventArgs e)
        {
            MainWindow main = new MainWindow();
            main.Show();
            this.Close();
        }

    }


}
