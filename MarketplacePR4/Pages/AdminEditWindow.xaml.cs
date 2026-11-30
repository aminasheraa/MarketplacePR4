
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Net.Http;
using System.Net.Http.Json;
using MarketplacePR4.Helpers;
using Newtonsoft.Json;

namespace MarketplacePR4.Pages
{
    public partial class AdminEditWindow : Window
    {
        private bool _isEdit;
        private ProductDTO _product = new ProductDTO();
        private CategoryDTO _category = new CategoryDTO();
        private bool _isCategoryEdit;
        private PickUpPointDTO _pickupPoint = new PickUpPointDTO();
        private bool _isPickUpPointEdit;

        public AdminEditWindow()
        {
            InitializeComponent();
        }

        private async Task LoadCategories()
        {
            using (HttpClient client = new HttpClient())
            {
                HttpResponseMessage response = await client.GetAsync("https://localhost:7001/api/Category");
                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Не удалось загрузить категории");
                    return;
                }
                string json = await response.Content.ReadAsStringAsync();
                List<CategoryDTO> categories = JsonConvert.DeserializeObject<List<CategoryDTO>>(json);
                _product.Categories = categories ?? new List<CategoryDTO>();
            }
        }

        private async Task LoadCategoryList()
        {
            using (HttpClient client = new HttpClient())
            {
                HttpResponseMessage response = await client.GetAsync("https://localhost:7001/api/Category");
                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Не удалось загрузить категории");
                    return;
                }
                string json = await response.Content.ReadAsStringAsync();
                List<CategoryDTO> categories = JsonConvert.DeserializeObject<List<CategoryDTO>>(json);
                CategoryList.ItemsSource = categories;
            }
        }

        public void ShowProduct()
        {
            ProductPanel.Visibility = Visibility.Visible;
            CategoryPanel.Visibility = Visibility.Collapsed;
            PickupPointPanel.Visibility = Visibility.Collapsed;
        }

        public async Task ShowCategory()
        {
            ProductPanel.Visibility = Visibility.Collapsed;
            CategoryPanel.Visibility = Visibility.Visible;
            PickupPointPanel.Visibility = Visibility.Collapsed;
            _isCategoryEdit = false;
            _category = new CategoryDTO();
            CategoryNameTextBox.Text = "";
            await LoadCategoryList();
        }

        public void ShowPickupPoint(PickUpPointDTO pickupPoint = null)
        {
            ProductPanel.Visibility = Visibility.Collapsed;
            CategoryPanel.Visibility = Visibility.Collapsed;
            PickupPointPanel.Visibility = Visibility.Visible;
            _isPickUpPointEdit = pickupPoint != null;
            _pickupPoint = pickupPoint == null ? new PickUpPointDTO() : new PickUpPointDTO { ID = pickupPoint.ID, Address = pickupPoint.Address };
            PickupPointTitle.Text = _isPickUpPointEdit ? "Редактирование ПВЗ" : "Добавление ПВЗ";
            PickupPointAddressTextBox.Text = _pickupPoint.Address;
        }

        private void EditProduct_Click(object sender, RoutedEventArgs e)
        {
            AdminEditWindow window = new AdminEditWindow();
            window.ShowProduct();
            window.ShowDialog();
        }

        private async void EditCategory_Click(object sender, RoutedEventArgs e)
        {
            AdminEditWindow window = new AdminEditWindow();
            await window.ShowCategory();
            window.ShowDialog();
        }

        private async void SaveProduct_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_product.Name))
            {
                MessageBox.Show("Введите название товара");
                return;
            }
            ProductDTO productDTO = new ProductDTO
            {
                ID = _product.ID,
                Name = _product.Name,
                CategoryID = _product.CategoryID,
                CategoryName = "",
                Description = _product.Description,
                Price = _product.Price,
                Image = _product.Image,
                Rating = 0,
                PackageCount = _product.PackageCount,
                IsAvailable = _product.IsAvailable,
                StockQuantity = _product.StockQuantity
            };
            using (HttpClient client = new HttpClient())
            {
                HttpResponseMessage response;
                if (_isEdit)
                    response = await client.PutAsJsonAsync("https://localhost:7001/api/Product/" + _product.ID, productDTO);
                else
                    response = await client.PostAsJsonAsync("https://localhost:7001/api/Product", productDTO);
                if (response.IsSuccessStatusCode)
                {
                    DialogResult = true;
                    Close();
                }
                else
                    MessageBox.Show("Ошибка сохранения: " + (int)response.StatusCode);
            }
        }

        private void EditSelectedCategory_Click(object sender, RoutedEventArgs e)
        {
            CategoryDTO selected = CategoryList.SelectedItem as CategoryDTO;
            if (selected == null)
            {
                MessageBox.Show("Выберите категорию");
                return;
            }
            _category = new CategoryDTO { ID = selected.ID, Name = selected.Name };
            _isCategoryEdit = true;
            CategoryNameTextBox.Text = _category.Name;
        }

        private async void OpenAddCategory_Click(object sender, RoutedEventArgs e)
        {
            string name = CategoryNameTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Введите название категории");
                return;
            }
            CategoryDTO newCategory = new CategoryDTO { Name = name };
            using (HttpClient client = new HttpClient())
            {
                HttpResponseMessage response = await client.PostAsJsonAsync("https://localhost:7001/api/Category", newCategory);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Категория добавлена!");
                    CategoryNameTextBox.Text = "";
                    await LoadCategoryList();
                    await LoadCategories();
                }
                else
                    MessageBox.Show("Ошибка добавления категории");
            }
        }

        private async void SaveCategory_Click(object sender, RoutedEventArgs e)
        {
            string name = CategoryNameTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Введите название категории");
                return;
            }
            if (!_isCategoryEdit)
            {
                MessageBox.Show("Сначала выберите категорию для редактирования");
                return;
            }
            _category.Name = name;
            using (HttpClient client = new HttpClient())
            {
                HttpResponseMessage response = await client.PutAsJsonAsync("https://localhost:7001/api/Category/" + _category.ID, _category);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Категория изменена!");
                    _isCategoryEdit = false;
                    CategoryNameTextBox.Text = "";
                    await LoadCategoryList();
                    await LoadCategories();
                }
                else
                    MessageBox.Show("Ошибка изменения категории");
            }
        }

        private async void SavePickupPoint_Click(object sender, RoutedEventArgs e)
        {
            string address = PickupPointAddressTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(address))
            {
                MessageBox.Show("Введите адрес ПВЗ");
                return;
            }
            _pickupPoint.Address = address;
            using (HttpClient client = new HttpClient())
            {
                HttpResponseMessage response;
                if (_isPickUpPointEdit)
                    response = await client.PutAsJsonAsync("https://localhost:7001/api/PVZ/" + _pickupPoint.ID, _pickupPoint);
                else
                    response = await client.PostAsJsonAsync("https://localhost:7001/api/PVZ", _pickupPoint);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Пункт выдачи сохранён!");
                    DialogResult = true;
                    Close();
                }
                else
                    MessageBox.Show("Ошибка сохранения ПВЗ: " + await response.Content.ReadAsStringAsync());
            }
        }
    }
}
