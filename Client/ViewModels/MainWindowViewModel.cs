using Client.Factories;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Client.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly PageViewFactory? _pageViewFactory;

    [ObservableProperty]
    public partial ViewModelBase CurrentView { get; set; } = new();

    public MainWindowViewModel() { }

    public MainWindowViewModel(PageViewFactory pageViewFactory)
    {
        _pageViewFactory = pageViewFactory;
        GoToHome();
    }


    [RelayCommand]
    private void GoToHome() => CurrentView = _pageViewFactory!.LoadPageViewModel(Enums.PageViewEnum.Home);
    [RelayCommand]
    private void GoToInventory() => CurrentView = _pageViewFactory!.LoadPageViewModel(Enums.PageViewEnum.Inventory);
    [RelayCommand]
    private void GoToSupplier() => CurrentView = _pageViewFactory!.LoadPageViewModel(Enums.PageViewEnum.Supplier);
    [RelayCommand]
    private void GoToPurchase() => CurrentView = _pageViewFactory!.LoadPageViewModel(Enums.PageViewEnum.Purchase);
    [RelayCommand]
    private void GoToRecipe() => CurrentView = _pageViewFactory!.LoadPageViewModel(Enums.PageViewEnum.Recipe);
}
