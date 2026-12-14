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

public partial class SupplierViewModel : ViewModelBase
{
    private readonly IGenericRepository<Supplier>? _repo;

    [ObservableProperty]
    public partial ObservableCollection<SupplierListDto> Suppliers { get; set; } = [];

    [ObservableProperty]
    public partial string SearchValue { get; set; } = string.Empty;

    public SupplierViewModel()
    {
        PageTitle = "Leverantörer";
    }
    public SupplierViewModel(IGenericRepository<Supplier> repo)
    {
        PageTitle = "Leverantörer";
        _repo = repo;
        Init();
    }
    [RelayCommand]
    private async Task Search()
    {
        Console.WriteLine(SearchValue);
        await LoadSupplier();
    }

    private async void Init()
    {
        await LoadSupplier();
    }
    [RelayCommand]
    private async Task Delete(int id)
    {
        try
        {
            if (_repo is null) return;

            var supplier = await _repo.FindByIdAsync(id);

            if (supplier is null) return;

            _repo.Delete(supplier);

            await _repo.SaveAllAsync();

            await LoadSupplier();
        }
        catch (Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }

    private async Task LoadSupplier()
    {
        try
        {
            if (_repo is not null)
            {
                var entities = await _repo.ListAsync(new SupplierSpecification(SearchValue, null));
                Suppliers = new ObservableCollection<SupplierListDto>([.. entities.Select(p => p.MapTo())]);
            }

        }

        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

}

