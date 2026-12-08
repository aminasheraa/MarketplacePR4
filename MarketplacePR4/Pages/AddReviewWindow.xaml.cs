using MarketplacePR4.Helpers;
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
using static System.Collections.Specialized.BitVector32;

namespace MarketplacePR4.Pages
{
    public partial class AddReviewWindow : Window
    {
        private int _productId;

        public AddReviewWindow(int productId)
        {
            InitializeComponent();
            _productId = productId;
            RatingCB.SelectedIndex = 0;
        }

        private void SendBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!Session.IsLoggedIn)
            {
                MessageBox.Show("Для написания отзыва нужно войти в аккаунт", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(ReviewTextTB.Text))
            {
                MessageBox.Show("Напишите текст отзыва", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            decimal rating = 5 - RatingCB.SelectedIndex;

            MessageBox.Show($"Отзыв отправлен!\nОценка: {rating}\nТекст: {ReviewTextTB.Text}", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

            DialogResult = true;
            Close();
        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
using System.Net.Http.Json;

namespace MarketplacePR4.Pages
{
    /// <summary>
    /// Логика взаимодействия для AddReviewWindow.xaml
    /// </summary>
    public partial class AddReviewWindow : Window
    {
        private int productID;
        public AddReviewWindow(int id)
        {
            InitializeComponent();

            productID = id;
            LoadData();
        }

        private async void LoadData()
        {
            var response = await Api.Http.GetAsync($"api/product/{productID}");

            if (!response.IsSuccessStatusCode)
            {
                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    MessageBox.Show("Необходимо авторизоваться.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                else if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                    MessageBox.Show("У вас нет прав для просмотра товара.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    MessageBox.Show("Товар не найден.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                else
                    MessageBox.Show("Не удалось загрузить товар.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);

                Close();
                return;
            }

            ProductDTO product = await response.Content.ReadFromJsonAsync<ProductDTO>();

            if (product != null)
                productTBl.Text = product.Name;
        }

        private void ratingTB_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !(char.IsDigit(e.Text[0]) || e.Text == "." || e.Text == ",");
        }

        private async void addReviewBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!decimal.TryParse(ratingTB.Text.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal rating) || rating < 1 || rating > 5 || decimal.Round(rating, 2) != rating)
            {
                MessageBox.Show("Введите оценку от 1 до 5, максимум два знака после запятой.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(descriptionTB.Text))
            {
                MessageBox.Show("Введите текст отзыва.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            PostReviewDTO reviewDTO = new PostReviewDTO
            {
                ProductID = productID,
                Rating = rating,
                Description = descriptionTB.Text.Trim()
            };

            var response = await Api.Http.PostAsJsonAsync("api/review/post", reviewDTO);

            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show("Отзыв успешно добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                Close();
            }
            else
            {
                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    MessageBox.Show("Необходимо авторизоваться.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    MessageBox.Show("Пользователь или товар не найден.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                else if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                    MessageBox.Show("Некорректные данные отзыва.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                else
                    MessageBox.Show("Не удалось добавить отзыв.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
