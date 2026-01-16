using Practise_5.Model;
using System.Collections.Generic;
using System.Windows;

namespace Practise_5
{
    public partial class MainWindow : Window
    {
        //private practise5_Entities db = new practise5_Entities();

        // 0 = гость, >0 = вошёл
        public static int CurrentUserId = 0;
        public static string CurrentUsername = "Гость";

        public static Dictionary<int, int> GuestCart = new Dictionary<int, int>();

        public MainWindow()
        {
            InitializeComponent();
            UpdateTop();
            MainFrame.Navigate(new Pages.ShopPage());
        }

        private void UpdateTop()
        {
            UserText.Text = CurrentUsername;
            LoginBtn.Visibility = (CurrentUserId == 0) ? Visibility.Visible : Visibility.Collapsed;
            LogoutBtn.Visibility = (CurrentUserId == 0) ? Visibility.Collapsed : Visibility.Visible;
        }

        private void Shop_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new Pages.ShopPage());
        }

        private void Cart_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new Pages.CartPage());
        }

        private void Orders_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new Pages.OrdersPage());
        }

        private void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            var w = new AuthWindow();
            w.Owner = this;

            if (w.ShowDialog() == true)
            {
                UpdateTop();
                MainFrame.Navigate(new Pages.ShopPage());
            }
        }

        private void LogoutBtn_Click(object sender, RoutedEventArgs e)
        {
            CurrentUserId = 0;
            CurrentUsername = "Гость";
            UpdateTop();
            MainFrame.Navigate(new Pages.ShopPage());
        }
    }
}
