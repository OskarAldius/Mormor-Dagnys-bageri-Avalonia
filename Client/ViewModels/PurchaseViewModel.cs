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

public partial class PurchaseViewModel : ViewModelBase
{
    private readonly IGenericRepository<Purchase>? _repo;
    [ObservableProperty]
    public partial ObservableCollection<PurchaseListDto> Purchases { get; set; } = [];

    [ObservableProperty]
    public partial string SearchValue { get; set; } = string.Empty;

    public PurchaseViewModel()
    {
        PageTitle = "Inköp";
    }
    public PurchaseViewModel(IGenericRepository<Purchase> repo)
    {
        PageTitle = "Inköp";
        _repo = repo;
        Init();
    }
    [RelayCommand]
    private async Task Search()
    {
        Console.WriteLine(SearchValue);
        await LoadPurchase();
    }

    private async void Init()
    {
        await LoadPurchase();
    }

    private async Task LoadPurchase()
    {
        try
        {
            if (_repo is not null)
            {
                var entities = await _repo.ListAsync(new PurchaseSpecification(SearchValue, null));
                Purchases = new ObservableCollection<PurchaseListDto>([.. entities.Select(p => p.MapTo())]);
            }

        }

        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
