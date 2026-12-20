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
using ChudoObuv.Data;
using ChudoObuv.Models;
using ChudoObuv.Views;

namespace ChudoObuv
{
    /// <summary>
    /// Логика взаимодействия для CatalogWindow.xaml
    /// </summary>
    public partial class CatalogWindow : Window
    {
        private Users _currentUser;
        private List<ProductCard> _allcards;
        public CatalogWindow(Users currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser;
            _allcards = new CatalogService().GetProductCards();
            ProductsList.ItemsSource = _allcards;
            SortComboBox.ItemsSource = new List<string> { "По умолчанию", "Цена по возрастанию", "Цена по убыванию" };
            SortComboBox.SelectedIndex = 0;
            var categories = new List<string>();
            categories.Add("Все категории");
            categories.AddRange(_allcards.Select(c => c.Category).Distinct().OrderBy(c=>c));
            FilterComboBox.ItemsSource = categories;
            FilterComboBox.SelectedIndex = 0;
            CountTextBlock.Text = $"{_allcards.Count} из {_allcards.Count}";
            
                
            if(currentUser == null)
            {
                UserInfoTextBlock.Text = "Гость";
                SortComboBox.IsEnabled = false;
                SearchTextBox.IsEnabled = false;
                FilterComboBox.IsEnabled = false;
            }
            else
            { using(var db = new ChudoObuvEntities1())
                {
                    UserInfoTextBlock.Text = currentUser.user_surname + " " + currentUser.user_firstname + " " + currentUser.user_patronymic;
                    var role = db.Roles.FirstOrDefault(r=>r.id_role==currentUser.id_role);
                    if(role!=null && (role.name =="Менеджер" || role.name == "Администратор"))
                        {
                        OrdersButton.Visibility = Visibility.Visible;

                        }

                }

            }
            UpdateCartButton();
        }
        private void UpdateCartButton()
        {
            ViewOrderButton.Visibility = Cart.Items.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
        }
        private void ProductsList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var card = ProductsList.SelectedItem as ProductCard;
            if (card == null) return;
            var window = new ProductWindow(card, _currentUser) { Owner = this };
            if (window.ShowDialog() == true)
                UpdateCartButton();
        }
        
        private void ApplyFilters()
        {
            IEnumerable<ProductCard> query = _allcards;
            var search = SearchTextBox.Text.Trim();
            if(!string.IsNullOrEmpty(search))
            {
                query = query.Where(c => c.Name.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 || (c.Description ?? "").IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0);
            }
            var category = FilterComboBox.SelectedItem as string;
            if(!string.IsNullOrEmpty (category) && category !="Все категории")
                    query = query.Where(c=>c.Category == category);
            var sort = SortComboBox.SelectedItem as string;
            if (sort == "Цена по возрастанию")
                query = query.OrderBy(c => c.FinalPrice);
            else if (sort == "Цена по убыванию")
                query = query.OrderByDescending(c => c.FinalPrice);
            var result = query.ToList();
            ProductsList.ItemsSource = result;
            CountTextBlock.Text= $"{result.Count} из {_allcards.Count}";
        }
        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
           new Views.LoginWindow().Show();
            Close();
        }
        private void OrdersButton_Click(Object sender, RoutedEventArgs e)
        {
            var window = new OrdersWindow(_currentUser) { Owner = this };
            window.ShowDialog();
            _allcards = new CatalogService().GetProductCards();
            ApplyFilters();
        }
        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();

        }

        private void FilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();

        }
        private void ViewOrderButton_Click(object sender, RoutedEventArgs e)
        {
            var window = new OrderWindow(_currentUser) { Owner = this };
            if (window.ShowDialog() == true)
            {
                _allcards = new CatalogService().GetProductCards();
                ApplyFilters();
                UpdateCartButton();
            }
        }
    }
}
