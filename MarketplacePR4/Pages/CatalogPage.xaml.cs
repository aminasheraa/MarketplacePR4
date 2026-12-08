using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MarketplacePR4.Pages
{
    public partial class CatalogPage : Page
    {
        private List<TempProductDTO> _allProducts;
        private List<TempCategoryDTO> _categories;

        public CatalogPage()
        {
            InitializeComponent();
            LoadMockData();
        }

        private void LoadMockData()
        {
            _categories = new List<TempCategoryDTO>
            {
                new TempCategoryDTO { ID = 1, Name = "Электроника" },
                new TempCategoryDTO { ID = 2, Name = "Бытовая техника" },
                new TempCategoryDTO { ID = 3, Name = "Одежда" },
                new TempCategoryDTO { ID = 4, Name = "Дом и интерьер" },
                new TempCategoryDTO { ID = 5, Name = "Спорт и отдых" }
            };

            CategoryCB.Items.Clear();
            CategoryCB.Items.Add("Все категории");
            foreach (var cat in _categories)
                CategoryCB.Items.Add(cat.Name);
            CategoryCB.SelectedIndex = 0;

            _allProducts = new List<TempProductDTO>
            {
                new TempProductDTO { ID = 1, Name = "Смартфон Samsung Galaxy", CategoryID = 1, Price = 45999, Rating = 4.8m },
                new TempProductDTO { ID = 2, Name = "Наушники беспроводные", CategoryID = 1, Price = 3999, Rating = 4.5m },
                new TempProductDTO { ID = 3, Name = "Ноутбук Lenovo", CategoryID = 1, Price = 67999, Rating = 4.7m },
                new TempProductDTO { ID = 4, Name = "Умные часы", CategoryID = 1, Price = 5999, Rating = 4.4m },
                new TempProductDTO { ID = 5, Name = "Портативная колонка", CategoryID = 1, Price = 2999, Rating = 4.3m },
                new TempProductDTO { ID = 6, Name = "Электрический чайник", CategoryID = 2, Price = 1999, Rating = 4.6m },
                new TempProductDTO { ID = 7, Name = "Кофемашина", CategoryID = 2, Price = 12999, Rating = 4.8m },
                new TempProductDTO { ID = 8, Name = "Пылесос", CategoryID = 2, Price = 8999, Rating = 4.5m },
                new TempProductDTO { ID = 9, Name = "Футболка базовая", CategoryID = 3, Price = 999, Rating = 4.2m },
                new TempProductDTO { ID = 10, Name = "Куртка демисезонная", CategoryID = 3, Price = 5999, Rating = 4.6m },
                new TempProductDTO { ID = 11, Name = "Кроссовки спортивные", CategoryID = 3, Price = 4499, Rating = 4.7m },
                new TempProductDTO { ID = 12, Name = "Настольная лампа", CategoryID = 4, Price = 1499, Rating = 4.3m },
                new TempProductDTO { ID = 13, Name = "Комплект постельного белья", CategoryID = 4, Price = 2499, Rating = 4.6m },
                new TempProductDTO { ID = 14, Name = "Коврик для йоги", CategoryID = 5, Price = 1299, Rating = 4.5m },
                new TempProductDTO { ID = 15, Name = "Гантели 5 кг", CategoryID = 5, Price = 1999, Rating = 4.4m }
            };

            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (_allProducts == null) return;

            IEnumerable<TempProductDTO> result = _allProducts;

            if (!string.IsNullOrWhiteSpace(SearchTB.Text))
            {
                string search = SearchTB.Text.Trim().ToLower();
                result = result.Where(p => p.Name != null && p.Name.ToLower().Contains(search));
            }

            if (CategoryCB.SelectedIndex > 0 && _categories != null)
            {
                int catId = _categories[CategoryCB.SelectedIndex - 1].ID;
                result = result.Where(p => p.CategoryID == catId);
            }

            if (decimal.TryParse(PriceFromTB.Text, out decimal from))
                result = result.Where(p => p.Price >= from);
            if (decimal.TryParse(PriceToTB.Text, out decimal to))
                result = result.Where(p => p.Price <= to);

            switch (SortCB.SelectedIndex)
            {
                case 1: result = result.OrderBy(p => p.Price); break;
                case 2: result = result.OrderByDescending(p => p.Price); break;
                case 3: result = result.OrderByDescending(p => p.Rating); break;
                case 4: result = result.OrderBy(p => p.Name); break;
            }

            ProductsList.ItemsSource = result.ToList();
        }

        private void SearchTB_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilters();
        private void CategoryCB_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilters();
        private void SortCB_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilters();
        private void ApplyBtn_Click(object sender, RoutedEventArgs e) => ApplyFilters();

        private void ProductCard_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is FrameworkElement el && el.DataContext is TempProductDTO product)
            {
                NavigationService.Navigate(new ProductPage(product.ID));
            }
        }
    }
}