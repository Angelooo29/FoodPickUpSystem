using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using FoodPickUpSystem.Pages.CommonPages;
using FoodPickUpSystem.Pages.StallPages;

namespace FoodPickUpSystem
{
    public partial class MainWindow : Window
    {
        private List<string> FilterItems { get; set; } = new List<string> { "All Stalls", "Food", "Drinks" };
        private Dictionary<string, List<string>> StallCategories { get; set; }
        private Dictionary<string, List<string>> StallDishes { get; set; }

        private void TestDatabaseConnection()
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    // Create database if not exists
                    db.Database.EnsureCreated();

                    // Test insert
                    db.Students.Add(new Student { Name = "Test Student" });
                    db.SaveChanges();

                    MessageBox.Show("✅ Database connection successful! Test record added.",
                                    "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Database connection failed:\n{ex.Message}",
                                "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public MainWindow()
        {
            InitializeComponent();

            TestDatabaseConnection();


            StallCategories = new Dictionary<string, List<string>>
            {
                { "STALL 1", new List<string> { "Food" } },
                { "STALL 2", new List<string> { "Food" } },
                { "STALL 3", new List<string> { "Drinks" } },
                { "STALL 4", new List<string> { "Food" } },
                { "STALL 5", new List<string> { "Food" } },
                { "STALL 6", new List<string> { "Drinks" } },
                { "STALL 7", new List<string> { "Food" } },
                { "STALL 8", new List<string> { "Drinks" } }
            };

            StallDishes = new Dictionary<string, List<string>>
            {
                { "STALL 1", new List<string> { " Adobo", "Menudo", "Caldereta","Bihon","Sisig", "Afritada", "Curry", "Bicol" } },
                { "STALL 2", new List<string> { " HamSandwich", "HotdogSpecial", "BurgerCheese", "HotdogStick", "EggSandwich", "HotdogHam", "BurgerEgg", "HotdogSandwich" } },
                { "STALL 3", new List<string> { " Caramel", "Spanish", "Matcha", "White", "Americano","Mocha", "Hazelnut", "Vanilla" } },
                { "STALL 4", new List<string> { " Adobo", "Menudo", "Caldereta", "Bihon", "Sisig", "Afritada", "Curry", "Bicol" } },
                { "STALL 5", new List<string> { " HotdogWaffle", "CheeseWaffle", "ChocoWaffle", "UbeWaffle", "HotCheeseWaffle", "ChocoChips", "DoubleCheese", "JumboHotdog" } },
                { "STALL 6", new List<string> { " Blue", "Choco", "Cappuccino", "Apple", "Season", "ChocoFrappe", "CCFrappe", "VanillaShake" } },
                { "STALL 7", new List<string> { " Adobo", "Menudo", "Caldereta", "Bihon", "Sisig", "Afritada", "Curry", "Bicol" } },
                { "STALL 8", new List<string> { " Mango.1", "Avocado", "Guyabano", "Melon", "Buko", "Choco", "Durian", "Banana" } }
            };

            if (All != null)
            {
                //All.ItemsSource = FilterItems;
                All.SelectedIndex = 0;
            }

            UpdateStallsVisibility();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void AccountToggle_Click(object sender, RoutedEventArgs e)
        {
            AccountPopup.IsOpen = AccountToggle.IsChecked == true;
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            // Optional: Clear session or user data here

            // Navigate to login page
            var loginWindow = new LoginPage(); // Replace with your actual login window class
            loginWindow.Show();
            this.Close(); // Close current main window
        }

        private void CartButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                CartPage cartPage = new CartPage();
                cartPage.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening cart: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void HomeButton_Click(object sender, RoutedEventArgs e)
        {
            if (SearchTextBox != null)
            {
                SearchTextBox.Text = "Search dishes or beverage (e.g. adobo, chicken, drinks)";
                SearchTextBox.Foreground = new SolidColorBrush(Colors.Gray);
            }

            if (All != null)
                All.SelectedIndex = 0;

            UpdateStallsVisibility();
            if (MainFrame != null)
                MainFrame.Content = null;
        }

        private void All_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateStallsVisibility();
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateStallsVisibility();
        }

        private void SearchTextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (SearchTextBox != null && SearchTextBox.Text == "Search dishes or beverage (e.g. adobo, chicken, drinks)")
            {
                SearchTextBox.Text = "";
                SearchTextBox.Foreground = new SolidColorBrush(Colors.Black);
            }
        }

        private void SearchTextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (SearchTextBox != null && string.IsNullOrWhiteSpace(SearchTextBox.Text))
            {
                SearchTextBox.Text = "Search dishes or beverage (e.g. adobo, chicken, drinks)";
                SearchTextBox.Foreground = new SolidColorBrush(Colors.Gray);
            }
        }

        private void ShowStallInfo(string stallName)
        {
            MessageBox.Show($"Opening menu for {stallName}. Add items to cart here!", "Stall Menu", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Stall1Button_Click(object sender, RoutedEventArgs e)
        {
            Stall1 stallWindow = new Stall1();
            stallWindow.Show();
            this.Hide();
        }

        private void Stall2Button_Click(object sender, RoutedEventArgs e)
        {
            Stall2 stallWindow = new Stall2();
            stallWindow.Show();
            this.Hide();
        }
        private void Stall3Button_Click(object sender, RoutedEventArgs e)
        {
            Stall3 stallWindow = new Stall3();
            stallWindow.Show();
            this.Hide();
        }
        private void Stall4Button_Click(object sender, RoutedEventArgs e)
        {
            Stall4 stallWindow = new Stall4();
            stallWindow.Show();
            this.Hide();
        }
        private void Stall5Button_Click(object sender, RoutedEventArgs e)
        {
            Stall5 stallWindow = new Stall5();
            stallWindow.Show();
            this.Hide();
        }
        private void Stall6Button_Click(object sender, RoutedEventArgs e)
        {
            Stall6 stallWindow = new Stall6();
            stallWindow.Show();
            this.Hide();
        }
        private void Stall7Button_Click(object sender, RoutedEventArgs e)
        {
            Stall7 stallWindow = new Stall7();
            stallWindow.Show();
            this.Hide();
        }
        private void Stall8Button_Click(object sender, RoutedEventArgs e)
        {
            Stall8 stallWindow = new Stall8();
            stallWindow.Show();
            this.Hide();
        }

        private bool HasMatchingDish(string stallName, string searchText)
        {
            return StallDishes.TryGetValue(stallName, out var dishes)
                && dishes.Any(d => d.Contains(searchText, StringComparison.OrdinalIgnoreCase));
        }

        private void UpdateStallsVisibility()
        {
            string filter = (All?.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "All Stalls";

            string searchText = SearchTextBox?.Text?.ToLower().Trim() ?? "";

            if (searchText.Contains("search dishes", StringComparison.OrdinalIgnoreCase))
                searchText = "";

            var stallMap = new Dictionary<string, (Border border, Grid grid)>
    {
                /*{ "STALL 1", (Stall1Border, Stall1Grid) },
                { "STALL 2", (Stall2Border, Stall2Grid) },
                { "STALL 3", (Stall3Border, Stall3Grid) },
                { "STALL 4", (Stall4Border, Stall4Grid) },
                { "STALL 5", (Stall5Border, Stall5Grid) },
                { "STALL 6", (Stall6Border, Stall6Grid) },
                { "STALL 7", (Stall7Border, Stall7Grid) },
                { "STALL 8", (Stall8Border, Stall8Grid) }*/
    };

            if (filter == "All Stalls" && string.IsNullOrWhiteSpace(searchText))
            {
                foreach (var stall in stallMap)
                {
                    var border = stall.Value.border;
                    Grid? grid = null;
                    if (border != null && VisualTreeHelper.GetChildrenCount(border) > 0)
                    {
                        grid = VisualTreeHelper.GetChild(border, 0) as Grid;
                    }

                    if (grid != null)
                    {
                        grid.Opacity = 1.0;
                        var button = grid.Children.OfType<Button>().FirstOrDefault();
                        if (button != null)
                        {
                            button.IsEnabled = true;
                            button.ToolTip = null;
                        }
                    }
                }
                return;
            }
        }
    }
}