using MarketplacePR4.Helpers;
using Newtonsoft.Json;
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
    /// <summary>
    /// Логика взаимодействия для PickMePage.xaml
    /// </summary>
    public partial class PickMePage : Page
    {
        public PickMePage()
        {
            InitializeComponent();
            Loaded += PickupPointsPage_Loaded;
        }

        private async void PickupPointsPage_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadPickupPoints();
        }

        private async Task LoadPickupPoints()
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    HttpResponseMessage response = await client.GetAsync(
                        "http://localhost:5009/api/Pickup"
                    );

                    if (!response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Не удалось загрузить пункты выдачи");
                        return;
                    }

                    string json = await response.Content.ReadAsStringAsync();

                    List<PickUpPointDTO> pickupPoints =
                        JsonConvert.DeserializeObject<List<PickUpPointDTO>>(json);

                    pickupPointsList.ItemsSource = pickupPoints;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки ПВЗ: " + ex.Message);
            }
        }

        private void backBtn_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService != null && NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }
        private void EditPickupPoint_Click(object sender, RoutedEventArgs e)
        {
            PickUpPointDTO pickup = (sender as Button).Tag as PickUpPointDTO;
            if (pickup == null) 
            {
                return;
            }
            AdminEditWindow window = new AdminEditWindow();
            window.ShowPickupPoint(pickup);
            window.ShowPickupPoint(pickupPoint);
            if (window.ShowDialog() == true) LoadPickupPoints();
        }


        private void AddPickupPoint_Click(object sender, RoutedEventArgs e)
        {
            AdminEditWindow window = new AdminEditWindow();
            window.ShowPickupPoint();
            if (window.ShowDialog() == true) LoadPickupPoints();
        }
    }
}
