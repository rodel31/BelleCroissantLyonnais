using System.Windows;
using BCL.Shared.Models;
using BelleCroissantLyonnais.Desktop.Services;

namespace BelleCroissantLyonnais.Desktop.Views
{
    public partial class ProductFormWindow : Window
    {
        private readonly ApiService _api;
        private readonly Product? _existingProduct;

        private readonly List<string> _categories = new()
        {
            "Bread", "Pastries", "Tarte", "Drinks", "Others"
        };

        public ProductFormWindow(Product? product, ApiService api)
        {
            InitializeComponent();
            _api = api;
            _existingProduct = product;

            LoadCategories();

            if (product != null)
                PopulateFields(product);
        }

        private void LoadCategories()
        {
            CategoryComboBox.ItemsSource = _categories;
        }

        private void PopulateFields(Product product)
        {
            Title = "Edit Product";
            CategoryComboBox.SelectedItem = product.Category;
            ProductNameTextBox.Text = product.ProductName;
            PriceTextBox.Text = product.Price.ToString();
            CostTextBox.Text = product.Cost.ToString();
            IntroducedDatePicker.SelectedDate = product.IntroducedDate;
            IsActiveCheckBox.IsChecked = product.IsActive;
            IsSeasonalCheckBox.IsChecked = product.IsSeasonal;
            DescriptionTextBox.Text = product.Description;
        }

        private async void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // Validate inputs
            if (string.IsNullOrWhiteSpace(ProductNameTextBox.Text))
            {
                ShowError("Product name is required.");
                return;
            }

            if (CategoryComboBox.SelectedItem == null)
            {
                ShowError("Please select a category.");
                return;
            }

            if (!decimal.TryParse(PriceTextBox.Text, out decimal price) || price <= 0)
            {
                ShowError("Price must be a positive number.");
                return;
            }

            if (!decimal.TryParse(CostTextBox.Text, out decimal cost) || cost <= 0)
            {
                ShowError("Cost must be a positive number.");
                return;
            }

            if (cost >= price)
            {
                ShowError("Cost must be less than Price.");
                return;
            }

            if (IntroducedDatePicker.SelectedDate == null)
            {
                ShowError("Introduced date is required.");
                return;
            }

            // Build the product object
            var product = new Product
            {
                ProductId = _existingProduct?.ProductId ?? 0,
                ProductName = ProductNameTextBox.Text.Trim(),
                Category = CategoryComboBox.SelectedItem.ToString()!,
                Price = price,
                Cost = cost,
                IntroducedDate = IntroducedDatePicker.SelectedDate.Value,
                IsActive = IsActiveCheckBox.IsChecked ?? false,
                IsSeasonal = IsSeasonalCheckBox.IsChecked ?? false,
                Description = DescriptionTextBox.Text.Trim()
            };

            // Call API
            bool success;
            if (_existingProduct == null)
                success = await _api.CreateProductAsync(product);
            else
                success = await _api.UpdateProductAsync(product);

            if (success)
            {
                MessageBox.Show(
                    _existingProduct == null
                        ? "Product added successfully!"
                        : "Product updated successfully!",
                    "Success",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                DialogResult = true;
                Close();
            }
            else
            {
                ShowError("Failed to save product. Please try again.");
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void ShowError(string message)
        {
            ErrorTextBlock.Text = message;
            ErrorTextBlock.Visibility = Visibility.Visible;
        }
    }
}