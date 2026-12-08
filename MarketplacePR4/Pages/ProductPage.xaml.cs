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
using System.Windows.Navigation;
using System.Windows.Shapes;
using static System.Collections.Specialized.BitVector32;

namespace MarketplacePR4.Pages
{
    // Временный класс для отзыва — удалим после слияния
    public partial class ProductPage : Page
    {
        private int _productId;
        private List<TempReviewDTO> _reviews;

        private List<TempProductDTO> _allProducts = new List<TempProductDTO>
        {
            new TempProductDTO { ID = 1, Name = "Смартфон Samsung Galaxy", CategoryID = 1, CategoryName = "Электроника", Price = 45999, Rating = 4.8m, Description = "Современный смартфон с большим экраном, мощным процессором и отличной камерой.", StockQuantity = 25, PackageCount = 1, IsAvailable = true },
            new TempProductDTO { ID = 2, Name = "Наушники беспроводные", CategoryID = 1, CategoryName = "Электроника", Price = 3999, Rating = 4.5m, Description = "Беспроводные наушники с качественным звуком и долгим временем работы.", StockQuantity = 50, PackageCount = 1, IsAvailable = true },
            new TempProductDTO { ID = 3, Name = "Ноутбук Lenovo", CategoryID = 1, CategoryName = "Электроника", Price = 67999, Rating = 4.7m, Description = "Ноутбук для работы и учёбы с производительным процессором.", StockQuantity = 12, PackageCount = 1, IsAvailable = true },
            new TempProductDTO { ID = 4, Name = "Умные часы", CategoryID = 1, CategoryName = "Электроника", Price = 5999, Rating = 4.4m, Description = "Умные часы с отслеживанием активности и уведомлениями.", StockQuantity = 30, PackageCount = 1, IsAvailable = true },
            new TempProductDTO { ID = 5, Name = "Портативная колонка", CategoryID = 1, CategoryName = "Электроника", Price = 2999, Rating = 4.3m, Description = "Компактная Bluetooth-колонка с мощным звуком.", StockQuantity = 40, PackageCount = 1, IsAvailable = true },
            new TempProductDTO { ID = 6, Name = "Электрический чайник", CategoryID = 2, CategoryName = "Бытовая техника", Price = 1999, Rating = 4.6m, Description = "Электрический чайник объёмом 1.7 литра с быстрым нагревом.", StockQuantity = 35, PackageCount = 1, IsAvailable = true },
            new TempProductDTO { ID = 7, Name = "Кофемашина", CategoryID = 2, CategoryName = "Бытовая техника", Price = 12999, Rating = 4.8m, Description = "Кофемашина для приготовления кофе дома с автоматическим капучинатором.", StockQuantity = 15, PackageCount = 1, IsAvailable = true },
            new TempProductDTO { ID = 8, Name = "Пылесос", CategoryID = 2, CategoryName = "Бытовая техника", Price = 8999, Rating = 4.5m, Description = "Пылесос для сухой уборки помещений с мощным всасыванием.", StockQuantity = 20, PackageCount = 1, IsAvailable = true },
            new TempProductDTO { ID = 9, Name = "Футболка базовая", CategoryID = 3, CategoryName = "Одежда", Price = 999, Rating = 4.2m, Description = "Хлопковая футболка повседневного стиля, мягкая и удобная.", StockQuantity = 100, PackageCount = 1, IsAvailable = true },
            new TempProductDTO { ID = 10, Name = "Куртка демисезонная", CategoryID = 3, CategoryName = "Одежда", Price = 5999, Rating = 4.6m, Description = "Лёгкая куртка для прохладной погоды, стильный дизайн.", StockQuantity = 18, PackageCount = 1, IsAvailable = true },
            new TempProductDTO { ID = 11, Name = "Кроссовки спортивные", CategoryID = 3, CategoryName = "Одежда", Price = 4499, Rating = 4.7m, Description = "Удобные кроссовки для повседневной носки и спорта.", StockQuantity = 30, PackageCount = 1, IsAvailable = true },
            new TempProductDTO { ID = 12, Name = "Настольная лампа", CategoryID = 4, CategoryName = "Дом и интерьер", Price = 1499, Rating = 4.3m, Description = "Настольная лампа для рабочего стола с регулировкой яркости.", StockQuantity = 25, PackageCount = 1, IsAvailable = true },
            new TempProductDTO { ID = 13, Name = "Комплект постельного белья", CategoryID = 4, CategoryName = "Дом и интерьер", Price = 2499, Rating = 4.6m, Description = "Комплект постельного белья из хлопка, приятный к телу.", StockQuantity = 22, PackageCount = 1, IsAvailable = true },
            new TempProductDTO { ID = 14, Name = "Коврик для йоги", CategoryID = 5, CategoryName = "Спорт и отдых", Price = 1299, Rating = 4.5m, Description = "Нескользящий коврик для занятий йогой и фитнесом.", StockQuantity = 45, PackageCount = 1, IsAvailable = true },
            new TempProductDTO { ID = 15, Name = "Гантели 5 кг", CategoryID = 5, CategoryName = "Спорт и отдых", Price = 1999, Rating = 4.4m, Description = "Пара гантелей для домашних тренировок, удобная форма.", StockQuantity = 28, PackageCount = 2, IsAvailable = true }
        };

        public ProductPage(int productId)
        {
            InitializeComponent();
            _productId = productId;
            LoadMockData();
        }

        private void LoadMockData()
        {
            // Находим товар по ID
            var product = _allProducts.FirstOrDefault(p => p.ID == _productId);

            if (product == null)
            {
                MessageBox.Show("Товар не найден", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Заполняем информацию о товаре
            ProductNameTB.Text = product.Name;
            ProductCategoryTB.Text = $"Категория: {product.CategoryName}";
            ProductRatingTB.Text = $"Рейтинг: {product.Rating:F1} ⭐";
            ProductPriceTB.Text = $"{product.Price:F0} руб";
            ProductDescriptionTB.Text = product.Description;
            ProductStockTB.Text = $"На складе: {product.StockQuantity} шт";
            ProductPackageTB.Text = product.PackageCount > 1 ? $"В упаковке: {product.PackageCount} шт" : "";
            ProductAvailableTB.Text = product.IsAvailable ? "✓ Доступен для покупки" : "✗ Недоступен";
            ProductAvailableTB.Foreground = product.IsAvailable ? System.Windows.Media.Brushes.Green : System.Windows.Media.Brushes.Red;

            // Тестовые отзывы (для всех товаров одинаковые, в реальности будут разные)
            _reviews = new List<TempReviewDTO>
            {
                new TempReviewDTO { ID = 1, Date = DateTime.Now.AddDays(-10), Rating = 5.0m, Description = "Отличный товар, работает быстро!", UserName = "Анна С." },
                new TempReviewDTO { ID = 2, Date = DateTime.Now.AddDays(-5), Rating = 4.5m, Description = "Хорошее качество, рекомендую.", UserName = "Дмитрий К." },
                new TempReviewDTO { ID = 3, Date = DateTime.Now.AddDays(-2), Rating = 4.8m, Description = "Супер, всё понравилось!", UserName = "Мария С." }
            };

            ReviewsList.ItemsSource = _reviews;
        }

        private void BackBtn_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack)
                NavigationService.GoBack();
        }

        private void AddToCartBtn_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Товар добавлен в корзину!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void AddToFavoritesBtn_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Товар добавлен в избранное!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void AddReviewBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!Session.IsLoggedIn)
            {
                MessageBox.Show("Для написания отзыва нужно войти в аккаунт", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var addReviewWindow = new AddReviewWindow(_productId);
            addReviewWindow.Owner = Window.GetWindow(this);

            if (addReviewWindow.ShowDialog() == true)
            {
                MessageBox.Show("Отзыв добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                // Здесь потом будет перезагрузка списка отзывов через API
            }
        }
    }
}