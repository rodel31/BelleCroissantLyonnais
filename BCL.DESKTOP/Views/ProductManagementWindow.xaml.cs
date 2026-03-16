using System.Windows;
using System.Windows.Controls;
using BCL.Shared.Models;
using BelleCroissantLyonnais.Desktop.Services;
using BelleCroissantLyonnais.Desktop.ViewModels;

namespace BelleCroissantLyonnais.Desktop.Views
{
    public partial class ProductManagementWindow : Window
    {
        private readonly ProductManagementViewModel _viewModel;

        public ProductManagementWindow()
        {
            InitializeComponent();
            _viewModel = new ProductManagementViewModel();
            DataContext = _viewModel;
            Loaded += async (s, e) => await _viewModel.LoadProductsAsync();
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var product = button?.Tag as Product;
            if (product == null) return;
            _viewModel.OpenProductForm(product);
        }

        private async void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var product = button?.Tag as Product;
            if (product == null) return;

            var result = MessageBox.Show(
                $"Are you sure you want to delete '{product.ProductName}'?",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                var success = await _viewModel.DeleteProductAsync(product.ProductId);

                if (success)
                    MessageBox.Show("Product deleted successfully!",
                        "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                else
                    MessageBox.Show("Failed to delete product. Please try again.",
                        "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}