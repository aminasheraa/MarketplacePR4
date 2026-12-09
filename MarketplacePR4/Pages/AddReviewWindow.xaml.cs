
using MarketplacePR4.Helpers;
using System;
using System.Net;
using System.Net.Http.Json;
using System.Windows;

namespace MarketplacePR4.Pages
{
    public partial class AddReviewWindow : Window
    {
        private int productID;

        public AddReviewWindow(int id)
        {
            InitializeComponent();

            productID = id;
            RatingCB.SelectedIndex = 0;
        }

        private async void SendBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!Session.IsLoggedIn)
            {
                MessageBox.Show("Для написания отзыва нужно войти в аккаунт.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (RatingCB.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите оценку.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(ReviewTextTB.Text))
            {
                MessageBox.Show("Напишите текст отзыва.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (ReviewTextTB.Text.Trim().Length > 4000)
            {
                MessageBox.Show("Текст отзыва не должен превышать 4000 символов.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            decimal rating = 5 - RatingCB.SelectedIndex;

            PostReviewDTO reviewDTO = new PostReviewDTO
            {
                ProductID = productID,
                Rating = rating,
                Description = ReviewTextTB.Text.Trim()
            };

            var response = await Api.Http.PostAsJsonAsync("api/review/post", reviewDTO);

            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show("Отзыв успешно добавлен!",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                DialogResult = true;
                Close();
            }
            else
            {
                if (response.StatusCode == HttpStatusCode.Unauthorized)
                    MessageBox.Show("Необходимо авторизоваться.",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);

                else if (response.StatusCode == HttpStatusCode.NotFound)
                    MessageBox.Show("Пользователь или товар не найден.",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);

                else if (response.StatusCode == HttpStatusCode.BadRequest)
                    MessageBox.Show("Некорректные данные отзыва.",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);

                else
                    MessageBox.Show("Не удалось добавить отзыв.",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
