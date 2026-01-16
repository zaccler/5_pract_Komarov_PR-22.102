using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using Practise_5.Model;

namespace Practise_5
{
    public partial class AuthWindow : Window
    {
        private practise5_Entities db = new practise5_Entities();

        public AuthWindow()
        {
            InitializeComponent();
        }

        public static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] sourceBytePassw = Encoding.UTF8.GetBytes(password);
                byte[] hashSourceBytePassw = sha256.ComputeHash(sourceBytePassw);
                string hashPassw = BitConverter.ToString(hashSourceBytePassw).Replace("-", string.Empty);
                return hashPassw;
            }
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            LoginError.Text = "";

            string u = LoginUsername.Text.Trim();
            string p = LoginPassword.Password;

            if (u.Length < 3 || p.Length < 3)
            {
                LoginError.Text = "Введите логин и пароль (>=3 символов).";
                return;
            }

            string h = HashPassword(p);
            var user = db.users.FirstOrDefault(x => x.username == u && x.passwordHash == h);

            if (user == null)
            {
                LoginError.Text = "Неверный логин или пароль.";
                return;
            }

            MainWindow.CurrentUserId = user.id;
            MainWindow.CurrentUsername = user.username;

            // перенос корзины гостя в БД
            foreach (var kv in MainWindow.GuestCart)
            {
                int pid = kv.Key;
                int qty = kv.Value;

                var row = db.carts.FirstOrDefault(x => x.userId == user.id && x.productId == pid);
                if (row == null)
                    db.carts.Add(new carts { userId = user.id, productId = pid, quantity = qty });
                else
                    row.quantity += qty;
            }
            db.SaveChanges();
            MainWindow.GuestCart.Clear();

            DialogResult = true;
            Close();
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            RegError.Text = "";

            string u = RegUsername.Text.Trim();
            string em = RegEmail.Text.Trim();
            string p = RegPassword.Password;

            if (u.Length < 3 || p.Length < 3 || em.IndexOf("@") < 0)
            {
                RegError.Text = "Проверь поля (логин>=3, email, пароль>=3).";
                return;
            }

            if (db.users.Any(x => x.username == u))
            {
                RegError.Text = "Логин занят.";
                return;
            }

            if (db.users.Any(x => x.email == em))
            {
                RegError.Text = "Email занят.";
                return;
            }

            var newUser = new users();
            newUser.username = u;
            newUser.email = em;
            newUser.passwordHash = HashPassword(p); 
            newUser.registrationDate = DateTime.Now;

            db.users.Add(newUser);
            db.SaveChanges();

            MainWindow.CurrentUserId = newUser.id;
            MainWindow.CurrentUsername = newUser.username;

            // перенос корзины гостя в БД
            foreach (var kv in MainWindow.GuestCart)
            {
                int pid = kv.Key;
                int qty = kv.Value;

                var row = db.carts.FirstOrDefault(x => x.userId == newUser.id && x.productId == pid);
                if (row == null)
                    db.carts.Add(new carts { userId = newUser.id, productId = pid, quantity = qty });
                else
                    row.quantity += qty;
            }
            db.SaveChanges();
            MainWindow.GuestCart.Clear();

            DialogResult = true;
            Close();
        }
    }
}
