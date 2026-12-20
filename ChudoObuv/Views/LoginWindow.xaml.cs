using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace ChudoObuv.Views
{
    /// <summary>
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            LoginTextBox.Focus();
        }
        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            using (var db = new ChudoObuvEntities1())
            {
                string login = LoginTextBox.Text.Trim();
                if (String.IsNullOrEmpty(login))
                {
                    MessageBox.Show("Строка пустая. Пожалуйста введите логин!", "Чудо Обувь - Вход",MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                var user = db.Users.FirstOrDefault(u => u.login == login);

                if (user == null)
                {
                    MessageBox.Show("Ошибка! Похоже такого пользователя не существует", "Чудо Обувь - Вход", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                else new CatalogWindow(user).Show();
                Close();
            }
                
                

        }
        
        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            new CatalogWindow(null).Show();
            Close();
        }
    }
}
