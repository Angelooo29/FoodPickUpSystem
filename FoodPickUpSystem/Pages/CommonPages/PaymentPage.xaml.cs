using System.Linq;
using System.Windows;
using System.Windows.Controls;
using FoodPickUpSystem.Models;
using FoodPickUpSystem.Pages.CommonPages.FoodPickUpSystem.Models;

namespace FoodPickUpSystem.Pages.CommonPages
{
    public partial class PaymentPage : Window
    {
        public PaymentPage()
        {
            InitializeComponent();
            LoadTotal();
            NameInput.Text = CurrentUser.FullName;
           
        }

        private void LoadTotal()
        {
            decimal total = CartStorage.Cart.Sum(item => item.Price * item.Quantity);
            TotalAmountLabel.Text = $"₱{total:F2}";
        }

        private async void ConfirmPayment_Click(object sender, RoutedEventArgs e)
        {
            string name = NameInput.Text.Trim();
            string contact = ContactInput.Text.Trim();
            string method = (PaymentMethod.SelectedItem as ComboBoxItem)?.Content.ToString();
            string reference = ReferenceInput.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(contact) || string.IsNullOrWhiteSpace(method))
            {
                MessageBox.Show("Please fill in all required fields.");
                return;
            }

            LoadingSpinner.Visibility = Visibility.Visible;
            await Task.Delay(2000);

            decimal total = CartStorage.Cart.Sum(item => item.Price * item.Quantity); 

            LoadingSpinner.Visibility = Visibility.Collapsed;
            CartStorage.Cart.Clear(); 

            ReceiptPage receipt = new ReceiptPage(name, contact, method, total);
            receipt.Show();
            this.Close();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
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
            MainWindow main = new MainWindow();
            main.Show();
            this.Close();
        }


        private void GoToPayment_Click(object sender, RoutedEventArgs e)
        {
            PaymentPage payment = new PaymentPage();
            payment.Show();
            this.Close();
        }


    }
}
