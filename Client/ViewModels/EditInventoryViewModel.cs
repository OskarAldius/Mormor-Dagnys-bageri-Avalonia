using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Client.DTOs;
using Client.Extensions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Entities;
using Core.Interfaces;
using Core.Specifications;

namespace Client.ViewModels;

public partial class EditInventoryViewModel : ViewModelBase
{
    private readonly IGenericRepository<Inventory>? _repository;
    private int _id;
    private readonly IGenericRepository<Supplier>? _supplierRepository;

    [ObservableProperty]
    public partial ObservableCollection<SupplierListDto> Suppliers { get; set; } = [];

    [ObservableProperty]
    public partial SupplierListDto? SelectedSupplier { get; set; }

    [ObservableProperty]
    public partial decimal QuantityKg { get; set; }
    [ObservableProperty]
    public partial decimal MinimumStockLevelKg { get; set; }
    [ObservableProperty]
    public partial string IngredientName { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string? ArticleNumber { get; set; } = string.Empty;
    [ObservableProperty]
    public partial decimal? PricePerKg { get; set; }

    public EditInventoryViewModel()
    {

    }
    public EditInventoryViewModel(
     IGenericRepository<Inventory> repository,
     IGenericRepository<Supplier> supplierRepository)
    {
        _repository = repository;
        _supplierRepository = supplierRepository;
        PageTitle = "Uppdatera råvara";
    }

    public async Task Init(int id)
    {
        _id = id;
        try
        {
            var suppliers = await _supplierRepository!.ListAsync(new SupplierSpecification(null, null));
            Suppliers = new ObservableCollection<SupplierListDto>([.. suppliers.Select(s => s.MapTo())]);

            var inventory = await FindInventory();
            if (inventory is null) return;

            QuantityKg = inventory.QuantityKg;
            MinimumStockLevelKg = inventory.MinimumStockLevelKg;
            IngredientName = inventory.Ingredient.IngredientName;

            var supplierProduct = inventory.Ingredient.SupplierProducts.FirstOrDefault();
            SelectedSupplier = Suppliers.FirstOrDefault(s => s.Id == supplierProduct?.SupplierId);
            ArticleNumber = supplierProduct?.ArticleNumber;
            PricePerKg = supplierProduct?.PricePerKg;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
    private async Task<Inventory?> FindInventory()
    {
        var result = await _repository!.ListAsync(new InventorySpecification(null, null, _id));
        return result.FirstOrDefault();
    }

    [RelayCommand]
    private async Task Save()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(IngredientName)) return;

            var inventory = await FindInventory();
            if (inventory is null) return;

            inventory.Ingredient.IngredientName = IngredientName;
            inventory.QuantityKg = QuantityKg;
            inventory.MinimumStockLevelKg = MinimumStockLevelKg;

            var supplierProduct = inventory.Ingredient.SupplierProducts
                .FirstOrDefault();

            if (supplierProduct != null)
            {
                supplierProduct.SupplierId = SelectedSupplier?.Id;
                supplierProduct.ArticleNumber = ArticleNumber!;
                supplierProduct.PricePerKg = PricePerKg ?? 0m;
            }

            await _repository!.SaveAllAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }


}
