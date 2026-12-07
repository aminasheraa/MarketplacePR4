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