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
using Infrastructure.Data.Migrations;

namespace Client.ViewModels;

public partial class InventoryViewModel : ViewModelBase
{
    private readonly IGenericRepository<Inventory>? _repo;

    [ObservableProperty]
    public partial ObservableCollection<InventoryListDto> Inventories { get; set; } = [];

    [ObservableProperty]
    public partial string SearchValue { get; set; } = string.Empty;


    public InventoryViewModel()
    {
        PageTitle = "Lager";
    }

    public InventoryViewModel(IGenericRepository<Inventory> repo)
    {
        PageTitle = "Lager";
        _repo = repo;
        Init();
    }

    [RelayCommand]
    private async Task Search()
    {
        await LoadInventory();
    }

    [RelayCommand]
    private async Task Delete(int id)
    {
        try
        {
            if (_repo is null) return;

            var inventory = await _repo.FindByIdAsync(id);

            if (inventory is null) return;

            _repo.Delete(inventory);

            await _repo.SaveAllAsync();

            await LoadInventory();
        }
        catch (Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }




    private async void Init()
    {
        await LoadInventory();
    }

    private async Task LoadInventory()
    {
        try
        {
            if (_repo is not null)
            {
                var entities = await _repo.ListAsync(new InventorySpecification(SearchValue, null));
                Inventories = new ObservableCollection<InventoryListDto>([.. entities.Select(p => p.MapTo())]);
            }

        }

        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
