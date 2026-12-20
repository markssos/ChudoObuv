using ChudoObuv.Data;
using ChudoObuv.Models;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace ChudoObuv.Views
{
    /// <summary>
    /// Логика взаимодействия для OrdersWindow.xaml
    /// </summary>
    public partial class OrdersWindow : Window
    {
        public Users _currentUser;
        private readonly bool _isAdmin;

        public OrdersWindow(Users currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser;
            UserInfoTextBlock.Text = currentUser.user_surname + " " + currentUser.user_firstname + " " + currentUser.user_patronymic;
            using (var db = new ChudoObuvEntities1())
            {
                var role = db.Roles.FirstOrDefault(r => r.id_role == currentUser.id_role);
                _isAdmin = role != null && role.name == "Администратор";
            }
            ReloadOrders();
        }

        private void ReloadOrders()
        {
            OrdersList.ItemsSource = new OrderService().GetOrders();
        }

        private void OpenDetails()
        {
            var order = OrdersList.SelectedItem as OrderCard;
            if (order == null)
            {
                MessageBox.Show("Выберите заказ в списке.", "Чудо Обувь — Заказы", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            var window = new OrderDetailsWindow(order, _isAdmin) { Owner = this };
            if (window.ShowDialog() == true)
                ReloadOrders();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void AddOrderButton_Click(object sender, RoutedEventArgs e)
        {
            Cart.Clear();
            var window = new AddOrderWindow(_currentUser) { Owner = this };
            if (window.ShowDialog() == true)
                ReloadOrders();
        }

        private void DeleteOrderButton_Click(object sender, RoutedEventArgs e)
        {
            var order = OrdersList.SelectedItem as OrderCard;
            if (order == null)
            {
                MessageBox.Show("Выберите заказ в списке.", "Чудо Обувь — Заказы", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            var result = MessageBox.Show($"Удалить заказ №{order.Id} клиента {order.ClientFIO}? Все позиции вернутся на склад.", "Чудо Обувь — Заказы", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes)
                return;
            new OrderService().DeleteOrder(order.Id);
            ReloadOrders();
        }

        private void DetailsButton_Click(object sender, RoutedEventArgs e)
        {
            OpenDetails();
        }

        private void OrdersList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            OpenDetails();
        }
    }
}
