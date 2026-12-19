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

public partial class AddInventoryViewModel : ViewModelBase
{
    private readonly IGenericRepository<Inventory>? _repository;
    private readonly IGenericRepository<Supplier>? _supplierRepository;

    [ObservableProperty]
    public partial ObservableCollection<SupplierListDto> Suppliers { get; set; } = [];

    [ObservableProperty]
    public partial SupplierListDto? SelectedSupplier { get; set; }

    [ObservableProperty]
    public partial string IngredientName { get; set; } = string.Empty;
    [ObservableProperty]
    public partial decimal QuantityKg { get; set; }
    [ObservableProperty]
    public partial decimal MinimumStockLevelKg { get; set; }
    [ObservableProperty]
    public partial string ArticleNumber { get; set; } = string.Empty;
    [ObservableProperty]
    public partial decimal PricePerKg { get; set; }

    public AddInventoryViewModel() { }

    public AddInventoryViewModel(
        IGenericRepository<Inventory> repository,
        IGenericRepository<Supplier> supplierRepository)
    {
        _repository = repository;
        _supplierRepository = supplierRepository;
        PageTitle = "Lägg till Inventory";
    }


    [RelayCommand]
    private async Task Save()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(IngredientName)
                || string.IsNullOrWhiteSpace(ArticleNumber)
                || SelectedSupplier is null) return;

            var inventory = new Inventory
            {
                QuantityKg = QuantityKg,
                MinimumStockLevelKg = MinimumStockLevelKg,
                Ingredient = new Ingredient
                {
                    IngredientName = IngredientName,
                    SupplierProducts =
                    [
                        new SupplierProduct
                        {
                            SupplierId = SelectedSupplier.Id,
                            ArticleNumber = ArticleNumber,
                            PricePerKg = PricePerKg
                        }
                    ]
                }
            };

            _repository!.Add(inventory);
            await _repository.SaveAllAsync();

            ClearData();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    public async Task Init()
    {
        try
        {
            var suppliers = await _supplierRepository!.ListAsync(new SupplierSpecification(null, null));
            Suppliers = new ObservableCollection<SupplierListDto>([.. suppliers.Select(s => s.MapTo())]);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
    private void ClearData()
    {
        IngredientName = string.Empty;
        QuantityKg = 0;
        MinimumStockLevelKg = 0;
        ArticleNumber = string.Empty;
        PricePerKg = 0;
        SelectedSupplier = null;
    }
}