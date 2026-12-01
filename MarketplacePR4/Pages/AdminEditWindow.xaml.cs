
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using MarketplacePR4.Helpers;
using Newtonsoft.Json;

namespace MarketplacePR4.Pages
{
    public partial class AdminEditWindow : Window
    {
        private readonly string apiUrl = "https://localhost:7001/api/";
        private ProductDTO _product = new ProductDTO();
        private CategoryDTO _category = new CategoryDTO();
        private PickUpPointDTO _pickupPoint = new PickUpPointDTO();
        private bool _isEdit;
        private bool _isCategoryEdit;
        private bool _isPickUpPointEdit;

        public AdminEditWindow()
        {
            InitializeComponent();
            ProductPanel.Visibility = Visibility.Collapsed;
            CategoryPanel.Visibility = Visibility.Collapsed;
            PickupPointPanel.Visibility = Visibility.Collapsed;
        }

        private async Task<List<CategoryDTO>> GetCategories()
        {
            using (HttpClient client = new HttpClient())
            {
                HttpResponseMessage response = await client.GetAsync(apiUrl + "Category");
                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Не удалось загрузить категории");
                    return new List<CategoryDTO>();
                }
                string json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<CategoryDTO>>(json) ?? new List<CategoryDTO>();
            }
        }

        private async Task LoadCategoryList()
        {
            List<CategoryDTO> categories = await GetCategories();
            CategoryList.ItemsSource = categories;
            using (HttpClient client = new HttpClient())
            {
                HttpResponseMessage response = await client.GetAsync("http://localhost:5009/api/Category");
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

        public async Task ShowProduct(ProductDTO product = null)
        {
            ProductPanel.Visibility = Visibility.Visible;
            CategoryPanel.Visibility = Visibility.Collapsed;
            PickupPointPanel.Visibility = Visibility.Collapsed;

            _isEdit = product != null;
            _product = product == null ? new ProductDTO() : new ProductDTO
            {
                ID = product.ID,
                Name = product.Name,
                CategoryID = product.CategoryID,
                CategoryName = product.CategoryName,
                Description = product.Description,
                Price = product.Price,
                Image = product.Image,
                Rating = product.Rating,
                PackageCount = product.PackageCount,
                IsAvailable = product.IsAvailable,
                StockQuantity = product.StockQuantity
            };

            ProductPanel.DataContext = _product;
            ProductCategoryComboBox.ItemsSource = await GetCategories();
            ProductCategoryComboBox.SelectedValue = _product.CategoryID;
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
            _pickupPoint = pickupPoint == null
                ? new PickUpPointDTO()
                : new PickUpPointDTO { ID = pickupPoint.ID, Address = pickupPoint.Address };

            PickupPointTitle.Text = _isPickUpPointEdit ? "Редактирование ПВЗ" : "Добавление ПВЗ";
            PickupPointAddressTextBox.Text = _pickupPoint.Address;
        }

        private async void EditProduct_Click(object sender, RoutedEventArgs e)
        {
            ProductDTO selected = (sender as FrameworkElement)?.Tag as ProductDTO;
            AdminEditWindow window = new AdminEditWindow();
            await window.ShowProduct(selected);
            if (window.ShowDialog() == true)
            {
                // Обновление списка товаров выполняется в окне, которое открыло редактор.
            }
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

            if (_product.CategoryID <= 0)
            {
                MessageBox.Show("Выберите категорию товара");
                return;
            }

            ProductDTO productDTO = new ProductDTO
            {
                ID = _product.ID,
                Name = _product.Name,
                CategoryID = _product.CategoryID,
                CategoryName = _product.CategoryName,
                Description = _product.Description,
                Price = _product.Price,
                Image = _product.Image,
                Rating = _product.Rating,
                PackageCount = _product.PackageCount,
                IsAvailable = _product.IsAvailable,
                StockQuantity = _product.StockQuantity
            };

            try
            {
                using (HttpClient client = new HttpClient())
                HttpResponseMessage response;
                if (_isEdit)
                    response = await client.PutAsJsonAsync("http://localhost:5009/api/Product/" + _product.ID, productDTO);
                else
                    response = await client.PostAsJsonAsync("http://localhost:5009/api/Product", productDTO);
                if (response.IsSuccessStatusCode)
                {
                    HttpResponseMessage response;
                    if (_isEdit)
                        response = await client.PutAsJsonAsync(apiUrl + "Product/" + _product.ID, productDTO);
                    else
                        response = await client.PostAsJsonAsync(apiUrl + "Product", productDTO);

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show(_isEdit ? "Товар изменён!" : "Товар добавлен!");
                        DialogResult = true;
                        Close();
                    }
                    else
                        MessageBox.Show("Ошибка сохранения товара: " + await response.Content.ReadAsStringAsync());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения: " + ex.Message);
            }
        }

        private async void OpenAddCategory_Click(object sender, RoutedEventArgs e)
        {
            AdminEditWindow window = new AdminEditWindow();
            await window.ShowCategory();
            window.ShowDialog();
            ProductCategoryComboBox.ItemsSource = await GetCategories();
        }

        private void EditSelectedCategory_Click(object sender, RoutedEventArgs e)
        {
            CategoryDTO selected = CategoryList.SelectedItem as CategoryDTO;
            if (selected == null)
            {
                MessageBox.Show("Сначала выберите категорию");
                return;
            }

            _category = new CategoryDTO { ID = selected.ID, Name = selected.Name };
            _isCategoryEdit = true;
            CategoryNameTextBox.Text = _category.Name;
        }

        private async Task AddCategoryAsync()
        {
            string name = CategoryNameTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Введите название категории");
                return;
            }

            CategoryDTO newCategory = new CategoryDTO { Name = name };

            try
            {
                using (HttpClient client = new HttpClient())
                HttpResponseMessage response = await client.PostAsJsonAsync("http://localhost:5009/api/Category", newCategory);
                if (response.IsSuccessStatusCode)
                {
                    HttpResponseMessage response = await client.PostAsJsonAsync(apiUrl + "Category", newCategory);
                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Категория добавлена!");
                        CategoryNameTextBox.Text = "";
                        _isCategoryEdit = false;
                        await LoadCategoryList();
                    }
                    else
                        MessageBox.Show("Ошибка добавления категории: " + await response.Content.ReadAsStringAsync());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения: " + ex.Message);
            }
        }

        private async void AddCategory_Click(object sender, RoutedEventArgs e)
        {
            await AddCategoryAsync();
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
                MessageBox.Show("Выберите категорию и нажмите «Редактировать выбранную категорию»");
                return;
            }

            _category.Name = name;

            try
            {
                using (HttpClient client = new HttpClient())
                HttpResponseMessage response = await client.PutAsJsonAsync("http://localhost:5009/api/Category/" + _category.ID, _category);
                if (response.IsSuccessStatusCode)
                {
                    HttpResponseMessage response = await client.PutAsJsonAsync(apiUrl + "Category/" + _category.ID, _category);
                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Категория изменена!");
                        _isCategoryEdit = false;
                        _category = new CategoryDTO();
                        CategoryNameTextBox.Text = "";
                        await LoadCategoryList();
                    }
                    else
                        MessageBox.Show("Ошибка изменения категории: " + await response.Content.ReadAsStringAsync());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения: " + ex.Message);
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

            try
            {
                using (HttpClient client = new HttpClient())
                HttpResponseMessage response;
                if (_isPickUpPointEdit)
                    response = await client.PutAsJsonAsync("http://localhost:5009/api/PVZ/" + _pickupPoint.ID, _pickupPoint);
                else
                    response = await client.PostAsJsonAsync("http://localhost:5009/api/PVZ", _pickupPoint);
                if (response.IsSuccessStatusCode)
                {
                    HttpResponseMessage response;
                    if (_isPickUpPointEdit)
                        response = await client.PutAsJsonAsync(apiUrl + "PVZ/" + _pickupPoint.ID, _pickupPoint);
                    else
                        response = await client.PostAsJsonAsync(apiUrl + "PVZ", _pickupPoint);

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
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения: " + ex.Message);
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
