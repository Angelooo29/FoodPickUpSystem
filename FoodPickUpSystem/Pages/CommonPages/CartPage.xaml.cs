using System.Linq;
using System.Windows;
using FoodPickUpSystem.Models;

namespace FoodPickUpSystem.Pages.CommonPages
{
    public partial class CartPage : Window
    {
        public CartPage()
        {
            InitializeComponent();
            RefreshCart();
        }

        private void RefreshCart()
        {
            CartList.ItemsSource = null;
            CartList.ItemsSource = CartStorage.Cart;

            decimal total = CartStorage.Cart.Sum(item => item.Price * item.Quantity);
            TotalPriceLabel.Text = $"₱{total:F2}";
        }

        private void IncreaseQuantity_Click(object sender, RoutedEventArgs e)
        {
            var item = (sender as FrameworkElement)?.DataContext as CartItem;
            if (item != null)
            {
                item.Quantity += 1;
                RefreshCart();
            }
        }

        private void DecreaseQuantity_Click(object sender, RoutedEventArgs e)
        {
            var item = (sender as FrameworkElement)?.DataContext as CartItem;
            if (item != null && item.Quantity > 1)
            {
                item.Quantity -= 1;
                RefreshCart();
            }
        }

        private void DeleteItem_Click(object sender, RoutedEventArgs e)
        {
            var item = (sender as FrameworkElement)?.DataContext as CartItem;
            if (item != null)
            {
                CartStorage.Cart.Remove(item);
                RefreshCart();
            }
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

        private void Home_Click(object sender, RoutedEventArgs e)
        {
            MainWindow main = new MainWindow();
            main.Show();
            this.Close();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            RefreshCart();
        }

        private void GoToPayment_Click(object sender, RoutedEventArgs e)
        {
            PaymentPage payment = new PaymentPage();
            payment.Show();
            this.Close();
        }
    }
}
