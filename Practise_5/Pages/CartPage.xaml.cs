using Practise_5.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Practise_5.Pages
{
    public partial class CartPage : Page
    {
        private practise5_Entities db = new practise5_Entities();

        public CartPage()
        {
            InitializeComponent();

            // по требованию: гость не оформляет
            CheckoutBtn.IsEnabled = (MainWindow.CurrentUserId != 0);

            Refresh();
        }

        private void Refresh()
        {
            var list = new List<dynamic>();
            decimal sum = 0;

            if (MainWindow.CurrentUserId == 0)
            {
                foreach (var kv in MainWindow.GuestCart)
                {
                    int pid = kv.Key;
                    int qty = kv.Value;

                    var p = db.products.FirstOrDefault(x => x.id == pid);
                    if (p == null) continue;

                    decimal total = p.price * qty;
                    sum += total;

                    list.Add(new
                    {
                        id = p.id,
                        name = p.name,
                        price = p.price,
                        quantity = qty,
                        total = total
                    });
                }
            }
            else
            {
                int uid = MainWindow.CurrentUserId;

                var rows = (from c in db.carts
                            join p in db.products on c.productId equals p.id
                            where c.userId == uid
                            select new
                            {
                                id = p.id,
                                name = p.name,
                                price = p.price,
                                quantity = c.quantity,
                                total = p.price * c.quantity
                            }).ToList();

                foreach (var r in rows)
                {
                    sum += r.total;
                    list.Add(r);
                }
            }

            UniqueText.Text = list.Count.ToString();
            TotalText.Text = sum.ToString() + " ₽";
            CartList.ItemsSource = list;
        }

        private void Plus_Click(object sender, RoutedEventArgs e)
        {
            int pid = (int)((Button)sender).Tag;

            if (MainWindow.CurrentUserId == 0)
            {
                if (MainWindow.GuestCart.ContainsKey(pid)) MainWindow.GuestCart[pid]++;
                else MainWindow.GuestCart[pid] = 1;
                Refresh();
                return;
            }

            int uid = MainWindow.CurrentUserId;
            var row = db.carts.First(x => x.userId == uid && x.productId == pid);
            row.quantity += 1;
            db.SaveChanges();
            Refresh();
        }

        private void Minus_Click(object sender, RoutedEventArgs e)
        {
            int pid = (int)((Button)sender).Tag;

            if (MainWindow.CurrentUserId == 0)
            {
                if (!MainWindow.GuestCart.ContainsKey(pid)) return;
                MainWindow.GuestCart[pid]--;
                if (MainWindow.GuestCart[pid] <= 0) MainWindow.GuestCart.Remove(pid);
                Refresh();
                return;
            }

            int uid = MainWindow.CurrentUserId;
            var row = db.carts.First(x => x.userId == uid && x.productId == pid);
            row.quantity -= 1;
            if (row.quantity <= 0) db.carts.Remove(row);
            db.SaveChanges();
            Refresh();
        }

        private void Remove_Click(object sender, RoutedEventArgs e)
        {
            int pid = (int)((Button)sender).Tag;

            if (MainWindow.CurrentUserId == 0)
            {
                if (MainWindow.GuestCart.ContainsKey(pid)) MainWindow.GuestCart.Remove(pid);
                Refresh();
                return;
            }

            int uid = MainWindow.CurrentUserId;
            var row = db.carts.First(x => x.userId == uid && x.productId == pid);
            db.carts.Remove(row);
            db.SaveChanges();
            Refresh();
        }

        private void CheckoutBtn_Click(object sender, RoutedEventArgs e)
        {
            if (MainWindow.CurrentUserId == 0) return;

            int uid = MainWindow.CurrentUserId;
            var cart = db.carts.Where(x => x.userId == uid).ToList();
            if (cart.Count == 0)
            {
                MessageBox.Show("Корзина пустая.");
                return;
            }

            int statusId = 1; // "В обработке"
            decimal total = 0;

            foreach (var c in cart)
            {
                var p = db.products.First(x => x.id == c.productId);
                total += p.price * c.quantity;
            }

            var order = new orders();
            order.userID = uid;
            order.orderDate = DateTime.Now;
            order.totalAmount = total;
            order.status = statusId;

            db.orders.Add(order);
            db.SaveChanges();

            foreach (var c in cart)
            {
                var p = db.products.First(x => x.id == c.productId);

                var oi = new orderItems();
                oi.orderId = order.id;
                oi.productID = p.id;
                oi.quantity = c.quantity;
                oi.priceAtOrder = p.price;

                db.orderItems.Add(oi);
            }

            foreach (var c in cart)
                db.carts.Remove(c);

            db.SaveChanges();

            MessageBox.Show("Заказ оформлен №" + order.id);
            Refresh();
        }
    }
}
