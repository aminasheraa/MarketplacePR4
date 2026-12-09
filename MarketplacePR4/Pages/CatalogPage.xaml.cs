
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using MarketplacePR4.Helpers;

namespace MarketplacePR4.Pages
{
    public partial class CatalogPage : Page
    {
        private List<ProductDTO> _allProducts;
        private List<CategoryDTO> _categories;
        private bool _isLoaded;

        public CatalogPage()
        {
            InitializeComponent();
        }

        private async void Page_Loaded(object sender, RoutedEventArgs e)
        {
            if (_isLoaded)
                return;

            await LoadData();
        }

        private async Task LoadData()
        {
            var result = await Api.SendAsync<List<ProductDTO>>(
                HttpMethod.Get, "api/product");

            if (!result.Ok)
            {
                MessageBox.Show(result.Error,
                    "Ошибка загрузки товаров",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return;
            }

            _allProducts = result.Data ?? new List<ProductDTO>();

            _categories = _allProducts
                .GroupBy(p => p.CategoryID)
                .Select(g => new CategoryDTO
                {
                    ID = g.First().CategoryID,
                    Name = g.First().CategoryName
                })
                .ToList();

            CategoryCB.Items.Clear();
            CategoryCB.Items.Add("Все категории");

            foreach (var category in _categories)
                CategoryCB.Items.Add(category.Name);

            CategoryCB.SelectedIndex = 0;
            SortCB.SelectedIndex = 0;

            _isLoaded = true;
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (_allProducts == null)
                return;

            IEnumerable<ProductDTO> result = _allProducts;

            if (!string.IsNullOrWhiteSpace(SearchTB.Text))
            {
                string search = SearchTB.Text.Trim().ToLower();
                result = result.Where(p =>
                    p.Name != null && p.Name.ToLower().Contains(search));
            }

            if (CategoryCB.SelectedIndex > 0 &&
                CategoryCB.SelectedIndex <= _categories.Count)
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

        private void ProductImage_Loaded(object sender, RoutedEventArgs e)
        {
            Image image = sender as Image;
            ProductDTO product = image.DataContext as ProductDTO;

            if (product == null || string.IsNullOrWhiteSpace(product.Image))
                return;

            string fileName = Path.GetFileName(
                product.Image.Replace('/', '\\'));

            string imagePath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Images",
                fileName);

            if (File.Exists(imagePath))
            {
                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(imagePath);
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();

                image.Source = bitmap;
            }
        }

        private void SearchTB_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void CategoryCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void SortCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void ApplyBtn_Click(object sender, RoutedEventArgs e)
        {
            ApplyFilters();
        }

        private void ProductCard_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is FrameworkElement el &&
                el.DataContext is ProductDTO product)
            {
                NavigationService.Navigate(new ProductPage(product.ID));
            }
        }

        private void TestBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new TestPage());
        }
    }
}
