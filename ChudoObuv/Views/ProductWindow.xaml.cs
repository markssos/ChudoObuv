using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ChudoObuv.Data;
using ChudoObuv.Models;

namespace ChudoObuv.Views
{
    public partial class ProductWindow : Window
    {
        private readonly ProductCard _card;
        private readonly Users _currentUser;

        public ProductWindow(ProductCard card, Users currentUser)
        {
            InitializeComponent();
            _card = card;
            _currentUser = currentUser;

            DataContext = card;
            var allSizes = new CatalogService().GetSizesForProduct(card.Id);
            SizesComboBox.ItemsSource = allSizes.Where(w=>w.Available>0).ToList();
            SizeRangeTextBlock.Text = "Размерный ряд: " + string.Join(", ", allSizes.Select(s=>s.Size.ToString("0.#")));
            if (SizesComboBox.Items.Count > 0)
                SizesComboBox.SelectedIndex = 0;
            QuantityTextBox.Text = "1";

            if (currentUser == null)
            {
                AddButton.Visibility = Visibility.Collapsed;
                GuestNote.Visibility = Visibility.Visible;
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var size = SizesComboBox.SelectedItem as SizeOption;
            if (size == null)
            {
                MessageBox.Show("Выберите размер.", "Чудо Обувь — Товар", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(QuantityTextBox.Text.Trim(), out int qty) || qty <= 0)
            {
                MessageBox.Show("Количество должно быть целым положительным числом.", "Чудо Обувь — Товар",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var existing = Cart.Items.FirstOrDefault(i => i.GoodId == _card.Id && i.SizeId == size.IdSize);
            int already = existing?.Quantity ?? 0;
            if (already + qty > size.Available)
            {
                MessageBox.Show($"Для размера {size.Size} доступно только {size.Available} пар.",
                    "Чудо Обувь — Товар", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (existing != null)
            {
                existing.Quantity += qty;
            }
            else
            {
                Cart.Items.Add(new CartItem
                {
                    GoodId = _card.Id,
                    Name = _card.Name,
                    ImagePath = _card.ImagePath,
                    SizeId = size.IdSize,
                    Size = size.Size,
                    Quantity = qty,
                    BasePrice = _card.Price,
                    UnitPrice = _card.FinalPrice,
                    Available = size.Available
                });
            }

            MessageBox.Show("Товар добавлен в заказ.", "Чудо Обувь — Товар", MessageBoxButton.OK, MessageBoxImage.Information);
            DialogResult = true;
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
