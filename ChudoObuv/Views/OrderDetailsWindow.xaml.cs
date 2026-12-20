using System;
using System.Linq;
using System.Windows;
using ChudoObuv.Data;
using ChudoObuv.Models;

namespace ChudoObuv.Views
{
    /// <summary>
    /// Логика взаимодействия для OrderDetailsWindow.xaml
    /// </summary>
    public partial class OrderDetailsWindow : Window
    {
        private readonly OrderCard _order;
        private readonly bool _canEdit;
        private bool _changed;
        public bool CanEdit => _canEdit;

        public OrderDetailsWindow(OrderCard order, bool canEdit)
        {
            InitializeComponent();
            _order = order;
            _canEdit = canEdit;
            OrderNumberTextBlock.Text = order.Id.ToString();
            ClientTextBlock.Text = order.ClientFIO;
            OrderDatePicker.SelectedDate = order.Date;
            OrderDatePicker.IsEnabled = canEdit;
            if (canEdit)
            {
                SaveDateButton.Visibility = Visibility.Visible;
                DeleteLineButton.Visibility = Visibility.Visible;
            }
            LoadLines();
        }

        public void LoadLines()
        {
            var lines = new OrderService().GetOrderLines(_order.Id);
            LinesList.ItemsSource = lines;
            TotalTextBlock.Text = $"{lines.Sum(l => l.Sum):N0} ₽";
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = _changed;
        }

        private void SaveDateButton_Click(object sender, RoutedEventArgs e)
        {
            if (OrderDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату заказа.", "Чудо Обувь — Состав заказа", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            new OrderService().UpdateOrderDate(_order.Id, OrderDatePicker.SelectedDate.Value);
            _order.Date = OrderDatePicker.SelectedDate.Value;
            _changed = true;
            MessageBox.Show("Дата заказа изменена.", "Чудо Обувь — Состав заказа", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void DeleteLineButton_Click(object sender, RoutedEventArgs e)
        {
            var line = LinesList.SelectedItem as OrderLine;
            if (line == null)
            {
                MessageBox.Show("Выберите позицию в списке.", "Чудо Обувь — Состав заказа", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            var result = MessageBox.Show($"Удалить позицию «{line.ProductName}» (размер {line.Size})? Вернуть на склад {line.Count} пар.", "Чудо Обувь — Состав заказа", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes)
                return;
            new OrderService().DeleteOrderPosition(line.PositionId);
            _changed = true;
            LoadLines();
        }
    }
}
