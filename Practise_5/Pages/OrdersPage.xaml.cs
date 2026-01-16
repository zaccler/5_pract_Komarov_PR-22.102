using Practise_5.Model;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Practise_5.Pages
{
    public partial class OrdersPage : Page
    {
        private practise5_Entities db = new practise5_Entities();

        public OrdersPage()
        {
            InitializeComponent();

            if (MainWindow.CurrentUserId == 0)
            {
                MessageBox.Show("Войдите, чтобы смотреть заказы.");
                return;
            }

            int uid = MainWindow.CurrentUserId;

            var list = (from o in db.orders
                        join s in db.orderStatus on o.status equals s.id
                        where o.userID == uid
                        orderby o.orderDate descending
                        select new
                        {
                            Id = o.id,
                            OrderDate = o.orderDate,
                            TotalAmount = o.totalAmount,
                            Status = s.status
                        }).ToList();

            OrdersList.ItemsSource = list;

            // чтобы сразу показывались детали первого заказа
            if (list.Count > 0)
                OrdersList.SelectedIndex = 0;
        }

        private void OrdersList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (OrdersList.SelectedItem == null) return;

            dynamic o = OrdersList.SelectedItem;
            int orderId = o.Id;

            DetailsTitle.Text = "Детали заказа №" + orderId;

            var items = (from oi in db.orderItems
                         join p in db.products on oi.productID equals p.id
                         where oi.orderId == orderId
                         select new
                         {
                             ProductName = p.name,
                             Quantity = oi.quantity,
                             PriceAtOrder = oi.priceAtOrder,
                             LineTotal = oi.quantity * oi.priceAtOrder
                         }).ToList();

            ItemsList.ItemsSource = items;
        }
    }
}
