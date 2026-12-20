using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ChudoObuv.Data;
using ChudoObuv.Models;

namespace ChudoObuv.Views
{
    /// <summary>
    /// Логика взаимодействия для AddOrderWindow.xaml
    /// </summary>
    public partial class AddOrderWindow : Window
    {
        private readonly Users _currentUser;
        private readonly List<ProductCard> _allCards;

        public AddOrderWindow(Users currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser;
            _allCards = new CatalogService().GetProductCards();

            using (var db = new ChudoObuvEntities1())
            {
                var roleId = db.Roles.Where(r => r.name == "Авторизованный пользователь").Select(r => r.id_role).FirstOrDefault();
                ClientComboBox.ItemsSource = db.Users
                    .Where(u => u.id_role == roleId)
                    .Select(u => new ClientOption
                    {
                        IdUser = u.id_user,
                        FIO = u.user_surname + " " + u.user_firstname + " " + u.user_patronymic
                    })
                    .ToList();
            }

            ProductsList.ItemsSource = _allCards;
            UpdateCartInfo();
        }

        private void UpdateCartInfo()
        {
            CartInfoTextBlock.Text = $"В заказе: {Cart.Items.Count} поз., сумма {Cart.Total:N0} ₽";
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var text = SearchTextBox.Text.Trim();
            var filtered = string.IsNullOrEmpty(text)
                ? _allCards
                : _allCards.Where(c => c.Name.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            ProductsList.ItemsSource = filtered;
        }

        private void ProductsList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var card = ProductsList.SelectedItem as ProductCard;
            if (card == null) return;
            var window = new ProductWindow(card, _currentUser) { Owner = this };
            window.ShowDialog();
            UpdateCartInfo();
        }

        private void ConfirmButton_Click(object sender, RoutedEventArgs e)
        {
            var client = ClientComboBox.SelectedItem as ClientOption;
            if (client == null)
            {
                MessageBox.Show("Выберите клиента.", "Чудо Обувь — Новый заказ", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (Cart.Items.Count == 0)
            {
                MessageBox.Show("Добавьте товары в заказ.", "Чудо Обувь — Новый заказ", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                int newId;
                using (var db = new ChudoObuvEntities1())
                using (var tx = db.Database.BeginTransaction())
                {
                    newId = db.Orders.Any() ? db.Orders.Max(o => o.id_order) + 1 : 1;
                    db.Orders.Add(new Orders { id_order = newId, date_order = DateTime.Now, id_user = client.IdUser });
                    foreach (var item in Cart.Items)
                    {
                        var stock = db.Warehouse.FirstOrDefault(w => w.Good_id == item.GoodId && w.id_size == item.SizeId);
                        if (stock == null || stock.count_remainder < item.Quantity)
                        {
                            MessageBox.Show($"Товара {item.Name} (размер {item.Size}) недостаточно на складе.", "Чудо Обувь — Новый заказ", MessageBoxButton.OK, MessageBoxImage.Warning);
                            tx.Rollback();
                            return;
                        }
                        stock.count_remainder -= item.Quantity;
                        db.Order_position.Add(new Order_position
                        {
                            id_order = newId,
                            good_id = item.GoodId,
                            id_size = item.SizeId,
                            count = item.Quantity,
                            price = item.UnitPrice
                        });
                    }
                    db.SaveChanges();
                    tx.Commit();
                }
                Cart.Clear();
                MessageBox.Show($"Заказ №{newId} сформирован.", "Чудо Обувь — Новый заказ", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сформировать заказ: " + ex.Message, "Чудо Обувь — Новый заказ", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            Cart.Clear();
            DialogResult = false;
        }
    }
}
