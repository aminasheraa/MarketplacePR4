
using MarketplacePR4.Helpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MarketplacePR4.Pages
{
    public partial class ProductPage : Page
    {
        private int _productId;
        private ProductDTO _product;

        public ProductPage(int productId)
        {
            InitializeComponent();
            _productId = productId;
        }

        private async void Page_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadProduct();
            await LoadReviews();
        }

        private async Task LoadProduct()
        {
            var result = await Api.SendAsync<ProductDTO>(
                HttpMethod.Get, "api/product/" + _productId);

            if (!result.Ok)
            {
                MessageBox.Show(result.Error,
                    "Ошибка загрузки товара",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return;
            }

            _product = result.Data;

            if (_product == null)
            {
                MessageBox.Show("Товар не найден.");
                return;
            }

            ProductNameTB.Text = _product.Name;
            ProductCategoryTB.Text = "Категория: " + _product.CategoryName;
            ProductRatingTB.Text = "Рейтинг: " + _product.Rating.ToString("F1") + " ⭐";
            ProductPriceTB.Text = _product.Price.ToString("N0") + " ₽";
            ProductDescriptionTB.Text = _product.Description;
            ProductStockTB.Text = "На складе: " + _product.StockQuantity + " шт.";

            ProductPackageTB.Text = _product.PackageCount > 1
                ? "В упаковке: " + _product.PackageCount + " шт."
                : "";

            ProductAvailableTB.Text = _product.IsAvailable
                ? "✓ Доступен для покупки"
                : "✗ Недоступен";

            ProductAvailableTB.Foreground = _product.IsAvailable
                ? Brushes.Green
                : Brushes.Red;

            AddToCartBtn.IsEnabled = _product.IsAvailable && _product.StockQuantity > 0;

            LoadProductImage();
        }

        private void LoadProductImage()
        {
            if (string.IsNullOrWhiteSpace(_product.Image))
                return;

            string fileName = Path.GetFileName(
                _product.Image.Replace('/', '\\'));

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

                ProductImage.Source = bitmap;
            }
        }

        private async Task LoadReviews()
        {
            var result = await Api.SendAsync<List<ReviewDTO>>(
                HttpMethod.Get, "api/review/product/" + _productId);

            if (!result.Ok)
            {
                MessageBox.Show(result.Error,
                    "Ошибка загрузки отзывов",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return;
            }

            ReviewsList.ItemsSource = result.Data ?? new List<ReviewDTO>();
        }

        private void BackBtn_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack)
                NavigationService.GoBack();
        }

        private async void AddToCartBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!Session.IsLoggedIn)
            {
                MessageBox.Show("Для добавления товара в корзину войдите в аккаунт.");
                return;
            }

            if (_product == null || !_product.IsAvailable || _product.StockQuantity <= 0)
            {
                MessageBox.Show("Товар сейчас недоступен.");
                return;
            }

            PostOrderDTO request = new PostOrderDTO
            {
                ProductID = _productId,
                Quantity = 1
            };

            var result = await Api.SendAsync<object>(
                HttpMethod.Post, "api/cart", request);

            if (!result.Ok)
            {
                if (result.Status == HttpStatusCode.Unauthorized)
                    MessageBox.Show("Необходимо войти в аккаунт.");
                else
                    MessageBox.Show(result.Error, "Ошибка");

                return;
            }

            MessageBox.Show("Товар добавлен в корзину!",
                "Успех",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private async void AddToFavoritesBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!Session.IsLoggedIn)
            {
                MessageBox.Show("Для добавления в избранное войдите в аккаунт.");
                return;
            }

            var result = await Api.SendAsync<object>(
                HttpMethod.Post, "savedproduct/" + _productId);

            if (!result.Ok)
            {
                if (result.Status == HttpStatusCode.Conflict)
                    MessageBox.Show("Этот товар уже находится в избранном.");
                else if (result.Status == HttpStatusCode.Unauthorized)
                    MessageBox.Show("Необходимо войти в аккаунт.");
                else
                    MessageBox.Show(result.Error, "Ошибка");

                return;
            }

            MessageBox.Show("Товар добавлен в избранное!",
                "Успех",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private async void AddReviewBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!Session.IsLoggedIn)
            {
                MessageBox.Show("Для написания отзыва нужно войти в аккаунт.");
                return;
            }

            var addReviewWindow = new AddReviewWindow(_productId);
            addReviewWindow.Owner = Window.GetWindow(this);

            if (addReviewWindow.ShowDialog() == true)
            {
                await LoadReviews();
                await LoadProduct();
            }
        }
    }
}
