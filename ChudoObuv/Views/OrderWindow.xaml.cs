using ChudoObuv.Data;
using ChudoObuv.Models;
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
    /// Логика взаимодействия для OrderWindow.xaml
    /// </summary>
    public partial class OrderWindow : Window
    {
        private Users _currentUser;
        public OrderWindow(Users currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser;
            OrderList.ItemsSource = Cart.Items;
            RefreshTotals();
        }
        private void RefreshTotals()
        {
            DiscountTextBlock.Text = $"Скидка: {Cart.TotalDiscount:N0} ₽"; 
            TotalTextBlock.Text = $"Итого: {Cart.Total:N0} ₽";
        }

        private void ConfirmButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                
                if (_currentUser != null && Cart.Items.Count > 0)
                {
                    using (var db = new ChudoObuvEntities1())
                    {
                        using (var tx = db.Database.BeginTransaction())
                        {
                            int newId = db.Orders.Any() ? db.Orders.Max(o => o.id_order) + 1 : 1;
                            Orders orderr = new Orders { id_order = newId, date_order = DateTime.Now, id_user = _currentUser.id_user };
                            db.Orders.Add(orderr);
                            foreach (var c in Cart.Items)
                            {
                                var stock = db.Warehouse.FirstOrDefault(w => w.Good_id == c.GoodId && w.id_size == c.SizeId);
                                if (stock == null || stock.count_remainder < c.Quantity)
                                {
                                    MessageBox.Show($"Товара {c.Name} (размер {c.Size}) недостаточно на складе.", "Чудо Обувь — Заказ", MessageBoxButton.OK, MessageBoxImage.Warning);
                                    tx.Rollback();
                                    return;
                                }
                                else
                                {
                                    stock.count_remainder -= c.Quantity;
                                    db.Order_position.Add(new Order_position { id_order = newId, good_id = c.GoodId, id_size = c.SizeId, count = c.Quantity, price = c.UnitPrice });
                                   
                                }

                            }
                            db.SaveChanges();
                            tx.Commit();
                            
                        }
                        Cart.Clear();
                        DialogResult = true;
                    }

                }

                else
                {
                    MessageBox.Show("Войдите в систему и добавьте товары в заказ.", "Чудо Обувь — Заказ", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }catch(Exception ex) {  MessageBox.Show("Не удалось оформить заказ" + ex.Message,"Чудо Обувь - Заказ",MessageBoxButton.OK,MessageBoxImage.Error); return;}
               

        }

        private void DecreaseButton_Click(object sender, RoutedEventArgs e)
        {
            var item = (sender as FrameworkElement)?.DataContext as CartItem;
            if (item == null) return;
            if (item.Quantity > 1)
            {
                item.Quantity--;
            }
            else
            {
                MessageBox.Show("Количество не может быть меньше 1. Чтобы убрать позицию, нажмите «Удалить».", "Чудо Обувь — Заказ", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            OrderList.Items.Refresh();
            RefreshTotals();
        }

        private void IncreaseButton_Click(object sender, RoutedEventArgs e)
        {
            var item = (sender as FrameworkElement)?.DataContext as CartItem;
            if (item == null) return;
            if (item.Quantity >= item.Available)
            {
                MessageBox.Show($"Для размера {item.Size} доступно только {item.Available} пар.", "Чудо Обувь — Заказ", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            else
            {
                item.Quantity++;
            }
            OrderList.Items.Refresh();
            RefreshTotals();

        }

        private void RemoveButton_Click(object sender,RoutedEventArgs e)
        {
            var item = (sender as FrameworkElement)?.DataContext as CartItem;
            if (item == null) return;
            MessageBoxResult messageBoxResult = MessageBox.Show("Вы действительно хотите удалить позицию из корзины?","Чудо Обувь - Заказы", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if(messageBoxResult == MessageBoxResult.Yes)
            {
                Cart.Items.Remove(item);
            }
            OrderList.Items.Refresh();
            RefreshTotals();
        }
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {

            DialogResult = false;

        }
    }
}
