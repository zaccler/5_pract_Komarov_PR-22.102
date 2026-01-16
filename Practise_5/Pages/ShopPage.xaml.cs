using Practise_5.Model;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Practise_5.Pages
{
    public partial class ShopPage : Page
    {
        private practise5_Entities db = new practise5_Entities();

        public ShopPage()
        {
            InitializeComponent();
            LoadCategories();
            LoadProducts();
        }

        private void LoadCategories()
        {
            CategoryBox.Items.Clear();
            CategoryBox.Items.Add(new ComboBoxItem { Content = "Все категории", Tag = null, IsSelected = true });

            foreach (var c in db.category.OrderBy(x => x.name).ToList())
                CategoryBox.Items.Add(new ComboBoxItem { Content = c.name, Tag = c.id });
        }

        private void LoadProducts()
        {
            int? cat = (CategoryBox.SelectedItem as ComboBoxItem)?.Tag as int?;
            string sort = (SortBox.SelectedItem as ComboBoxItem)?.Tag as string;

            var q = db.products.AsQueryable();

            if (cat != null)
                q = q.Where(p => p.categoryID == cat.Value);

            if (sort == "name_desc") q = q.OrderByDescending(p => p.name);
            else if (sort == "price_asc") q = q.OrderBy(p => p.price);
            else if (sort == "price_desc") q = q.OrderByDescending(p => p.price);
            else q = q.OrderBy(p => p.name);

            ProductsItems.ItemsSource = q.ToList();
        }

        private void FilterChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded) return;
            LoadProducts();
        }

        private void AddToCart_Click(object sender, RoutedEventArgs e)
        {
            int pid = (int)((Button)sender).Tag;

            // гость -> локальная корзина
            if (MainWindow.CurrentUserId == 0)
            {
                if (MainWindow.GuestCart.ContainsKey(pid)) MainWindow.GuestCart[pid]++;
                else MainWindow.GuestCart[pid] = 1;

                MessageBox.Show("Добавлено (гость).");
                return;
            }

            // вошёл -> БД
            int uid = MainWindow.CurrentUserId;

            var row = db.carts.FirstOrDefault(x => x.userId == uid && x.productId == pid);
            if (row == null)
                db.carts.Add(new carts { userId = uid, productId = pid, quantity = 1 });
            else
                row.quantity += 1;

            db.SaveChanges();
            MessageBox.Show("Добавлено в корзину.");
        }
    }
}
