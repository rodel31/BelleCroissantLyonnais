using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using BCL.Shared.Models;
using BelleCroissantLyonnais.Desktop.Services;
using BelleCroissantLyonnais.Desktop.Views;

namespace BelleCroissantLyonnais.Desktop.ViewModels
{
    public class ProductManagementViewModel : INotifyPropertyChanged
    {
        private readonly ApiService _api = new();
        private List<Product> _allProducts = new();
        private string _searchText = string.Empty;

        public ObservableCollection<Product> FilteredProducts { get; } = new();

        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
                FilterProducts();
            }
        }

        public ICommand AddProductCommand =>
            new RelayCommand(() => OpenProductForm(null));

        public async Task LoadProductsAsync()
        {
            _allProducts = await _api.GetProductsAsync();
            FilterProducts();
        }

        private void FilterProducts()
        {
            FilteredProducts.Clear();
            var filtered = string.IsNullOrWhiteSpace(_searchText)
                ? _allProducts
                : _allProducts.Where(p =>
                    p.ProductName.Contains(_searchText,
                        StringComparison.OrdinalIgnoreCase) ||
                    p.Category.Contains(_searchText,
                        StringComparison.OrdinalIgnoreCase));

            foreach (var p in filtered)
                FilteredProducts.Add(p);
        }

        public void OpenProductForm(Product? product)
        {
            var form = new ProductFormWindow(product, _api);
            form.ShowDialog();
            _ = LoadProductsAsync();
        }

        public async Task<bool> DeleteProductAsync(int productId)
        {
            var success = await _api.DeleteProductAsync(productId);
            if (success)
                await LoadProductsAsync();
            return success;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}








//using System.Collections.ObjectModel;
//using System.ComponentModel;
//using System.Runtime.CompilerServices;
//using System.Windows.Input;
//using BCL.Shared.Models;
//using BelleCroissantLyonnais.Desktop;
//using BelleCroissantLyonnais.Desktop.Views;     // ← for ProductFormWindow
//using BelleCroissantLyonnais.Desktop.Services;


//public class ProductManagementViewModel : INotifyPropertyChanged
//{
//    private readonly ApiService _api = new();
//    private List<Product> _allProducts = new();
//    private string _searchText = string.Empty;

//    public ObservableCollection<Product> FilteredProducts { get; } = new();

//    public string SearchText
//    {
//        get => _searchText;
//        set
//        {
//            _searchText = value;
//            OnPropertyChanged();
//            FilterProducts();
//        }
//    }

//    public ICommand AddProductCommand => new RelayCommand(() => OpenProductForm(null));

//    public async Task LoadProductsAsync()
//    {
//        _allProducts = await _api.GetProductsAsync();
//        FilterProducts();
//    }

//    private void FilterProducts()
//    {
//        FilteredProducts.Clear();
//        var filtered = string.IsNullOrWhiteSpace(_searchText)
//            ? _allProducts
//            : _allProducts.Where(p =>
//                p.ProductName.Contains(_searchText, StringComparison.OrdinalIgnoreCase) ||
//                p.Category.Contains(_searchText, StringComparison.OrdinalIgnoreCase));

//        foreach (var p in filtered)
//            FilteredProducts.Add(p);
//    }

//    //public void OpenProductForm(Product? product)
//    //{
//    //    var form = new ProductFormWindow(product, _api);
//    //    form.ShowDialog();
//    //    _ = LoadProductsAsync();
//    //}
//    public void OpenProductForm(Product? product)
//    {
//        var form = new ProductFormWindow(product, _api);
//        form.ShowDialog();
//        _ = LoadProductsAsync(); // refresh list after form closes
//    }

//    public event PropertyChangedEventHandler? PropertyChanged;
//    protected void OnPropertyChanged([CallerMemberName] string? name = null)
//        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
//}