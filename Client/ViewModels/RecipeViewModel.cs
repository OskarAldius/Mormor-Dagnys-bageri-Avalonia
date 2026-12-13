using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Client.DTOs;
using Client.Extensions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Entities;
using Core.Interfaces;
using Core.Specifications;

namespace Client.ViewModels;

public partial class RecipeViewModel : ViewModelBase
{
    private readonly IGenericRepository<Recipe>? _repo;
    [ObservableProperty]
    public partial ObservableCollection<RecipeListDto> Recipes { get; set; } = [];
    [ObservableProperty]
    public partial string SearchValue { get; set; } = string.Empty;

    public RecipeViewModel()
    {
        PageTitle = "Recept";
    }
    public RecipeViewModel(IGenericRepository<Recipe> repo)
    {
        PageTitle = "Recept";
        _repo = repo;
        Init();
    }

    [RelayCommand]
    private async Task Search()
    {
        Console.WriteLine(SearchValue);
        await LoadRecipe();
    }

    private async void Init()
    {
        await LoadRecipe();
    }

    private async Task LoadRecipe()
    {
        try
        {
            if (_repo is not null)
            {
                var entities = await _repo.ListAsync(new RecipeSpecification(SearchValue, null));
                Recipes = new ObservableCollection<RecipeListDto>([.. entities.Select(p => p.MapTo())]);
            }

        }

        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
