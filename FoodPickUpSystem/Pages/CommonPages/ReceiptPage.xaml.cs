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

            string orderLetter = ((char)new Random().Next('A', 'Z' + 1)).ToString();
            string orderDigits = new Random().Next(0, 1000000).ToString("D6");
            string orderNumber = $"{orderLetter}-{orderDigits}";

            OrderNumber.Text = $"Order No.: {orderNumber}";

            CustomerName.Text = $"Customer Name: {customerName}";
            ContactNumber.Text = $"Contact: {contact}";
            PaymentMethodLabel.Text = $"Payment Method: {method}";
            DateLabel.Text = $"Date: {DateTime.Now:yyyy-MM-dd hh:mm tt}";

            ReceiptItems.ItemsSource = purchasedItems;
            TotalLabel.Text = $"Total: ₱{total:F2}";
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to close the program?", "Exit Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                App.Current.Shutdown();
            }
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
