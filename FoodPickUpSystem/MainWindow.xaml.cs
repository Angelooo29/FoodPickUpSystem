using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using FoodPickUpSystem.Pages.CommonPages;
using FoodPickUpSystem.Pages.StallPages;
using MySql.Data.MySqlClient;
using FoodPickUpSystem.Pages.CommonPages.FoodPickUpSystem.Models;

namespace FoodPickUpSystem
{
    public partial class MainWindow : Window
    {
        private Dictionary<string, List<string>> StallCategories = new()
        {
            { "STALL 1", new() { "Food" } },
            { "STALL 2", new() { "Food" } },
            { "STALL 3", new() { "Drinks" } },
            { "STALL 4", new() { "Food" } },
            { "STALL 5", new() { "Food" } },
            { "STALL 6", new() { "Drinks" } },
            { "STALL 7", new() { "Food" } },
            { "STALL 8", new() { "Drinks" } }
        };

        private Dictionary<string, List<string>> StallDishes = new()
        {
            { "STALL 1", new() { "Adobo", "Menudo", "Caldereta", "Bihon", "Sisig", "Afritada", "Curry", "Bicol" } },
            { "STALL 2", new() { "HamSandwich", "HotdogSpecial", "BurgerCheese", "HotdogStick", "EggSandwich", "HotdogHam", "BurgerEgg", "HotdogSandwich" } },
            { "STALL 3", new() { "Caramel", "Spanish", "Matcha", "White", "Americano", "Mocha", "Hazelnut", "Vanilla" } },
            { "STALL 4", new() { "Adobo", "Menudo", "Caldereta", "Bihon", "Sisig", "Afritada", "Curry", "Bicol" } },
            { "STALL 5", new() { "HotdogWaffle", "CheeseWaffle", "ChocoWaffle", "UbeWaffle", "HotCheeseWaffle", "ChocoChips", "DoubleCheese", "JumboHotdog" } },
            { "STALL 6", new() { "Blue", "Choco", "Cappuccino", "Apple", "Season", "ChocoFrappe", "CCFrappe", "VanillaShake" } },
            { "STALL 7", new() { "Adobo", "Menudo", "Caldereta", "Bihon", "Sisig", "Afritada", "Curry", "Bicol" } },
            { "STALL 8", new() { "Mango", "Avocado", "Guyabano", "Melon", "Buko", "Choco", "Durian", "Banana" } }
        };

        private Dictionary<string, string> StallNames = new();

        public MainWindow()
        {
            InitializeComponent();
            AccountName.Text = CurrentUser.FullName;
            LoadStallNamesFromDatabase();
            UpdateStallsVisibility();
        }

        private void LoadStallNamesFromDatabase()
        {
            string connectionString = "server=localhost;user=root;password=lester123;database=fps_db;";
            using var conn = new MySqlConnection(connectionString);
            conn.Open();

            string query = "SELECT stall_number, stall_name FROM Stalls";
            using var cmd = new MySqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                string number = reader.GetInt32("stall_number").ToString();
                string name = reader.GetString("stall_name");
                StallNames[$"STALL {number}"] = name;
            }

            SetStallLabel(Stall1Label, "STALL 1");
            SetStallLabel(Stall2Label, "STALL 2");
            SetStallLabel(Stall3Label, "STALL 3");
            SetStallLabel(Stall4Label, "STALL 4");
            SetStallLabel(Stall5Label, "STALL 5");
            SetStallLabel(Stall6Label, "STALL 6");
            SetStallLabel(Stall7Label, "STALL 7");
            SetStallLabel(Stall8Label, "STALL 8");
        }

        private void SetStallLabel(TextBlock label, string stallKey)
        {
            if (label != null && StallNames.ContainsKey(stallKey))
            {
                label.Text = $"Stall {stallKey.Last()} : {StallNames[stallKey]}";
            }
        }

        private void Stall1Button_Click(object sender, RoutedEventArgs e) => OpenStall(new Stall1());
        private void Stall2Button_Click(object sender, RoutedEventArgs e) => OpenStall(new Stall2());
        private void Stall3Button_Click(object sender, RoutedEventArgs e) => OpenStall(new Stall3());
        private void Stall4Button_Click(object sender, RoutedEventArgs e) => OpenStall(new Stall4());
        private void Stall5Button_Click(object sender, RoutedEventArgs e) => OpenStall(new Stall5());
        private void Stall6Button_Click(object sender, RoutedEventArgs e) => OpenStall(new Stall6());
        private void Stall7Button_Click(object sender, RoutedEventArgs e) => OpenStall(new Stall7());
        private void Stall8Button_Click(object sender, RoutedEventArgs e) => OpenStall(new Stall8());

        private void OpenStall(Window stallWindow)
        {
            stallWindow.Show();
            this.Hide();
        }

        private void AccountToggle_Click(object sender, RoutedEventArgs e)
        {
            AccountPopup.IsOpen = AccountToggle.IsChecked == true;
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            var loginWindow = new LoginPage();
            loginWindow.Show();
            this.Close();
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

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to close the program?", "Exit Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                App.Current.Shutdown();
            }
        }
        private void MinimizeButton_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;

        private void UpdateStallsVisibility()
        {
            string selectedCategory = (All?.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "All Stalls";
            string searchText = SearchTextBox?.Text?.ToLower().Trim() ?? "";

            if (searchText.Contains("search dishes") || string.IsNullOrWhiteSpace(searchText))
                searchText = "";

            var stallButtons = new Dictionary<string, Button>
            {
                { "STALL 1", Stall1Button },
                { "STALL 2", Stall2Button },
                { "STALL 3", Stall3Button },
                { "STALL 4", Stall4Button },
                { "STALL 5", Stall5Button },
                { "STALL 6", Stall6Button },
                { "STALL 7", Stall7Button },
                { "STALL 8", Stall8Button }
            };

            foreach (var stall in stallButtons)
            {
                bool matchesCategory = true;
                bool matchesSearch = true;

                if (selectedCategory != "All Stalls")
                {
                    if (StallCategories.TryGetValue(stall.Key, out var categories))
                    {
                        matchesCategory = categories?.Contains(selectedCategory) == true;
                    }
                    else
                    {
                        matchesCategory = false;
                    }
                }

                if (!string.IsNullOrEmpty(searchText))
                {
                    matchesSearch = HasMatchingDish(stall.Key, searchText);
                }

                if (stall.Value != null)
                {
                    stall.Value.Visibility = (matchesCategory && matchesSearch) ? Visibility.Visible : Visibility.Collapsed;
                }
            }
        }

        private bool HasMatchingDish(string stallName, string searchText)
        {
            return StallDishes.TryGetValue(stallName, out var dishes)
                && dishes.Any(d => d.Contains(searchText, StringComparison.OrdinalIgnoreCase));
        }

        private void All_SelectionChanged(object sender, SelectionChangedEventArgs e) => UpdateStallsVisibility();
        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e) => UpdateStallsVisibility();

        private void SearchTextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (SearchTextBox.Text == "Search dishes or beverage (e.g. adobo, chicken, drinks)")
            {
                SearchTextBox.Text = "";
                SearchTextBox.Foreground = new SolidColorBrush(Colors.Black);
            }
        }

        private void SearchTextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SearchTextBox.Text))
            {
                SearchTextBox.Text = "Search dishes or beverage (e.g. adobo, chicken, drinks)";
                SearchTextBox.Foreground = new SolidColorBrush(Colors.Gray);
            }
        }
    }
}