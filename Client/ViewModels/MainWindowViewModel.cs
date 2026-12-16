using System.Threading.Tasks;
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
    [RelayCommand]
    private void GoToAddSupplier() => CurrentView = _pageViewFactory!.LoadPageViewModel(Enums.PageViewEnum.AddSupplier);

    [RelayCommand]
    private async Task GoToEditSupplier(int id)
    {
        var vm = (EditSupplierViewModel)_pageViewFactory!.LoadPageViewModel(Enums.PageViewEnum.EditSupplier);
        await vm.Init(id);
        CurrentView = vm;
    }
    [RelayCommand]
    private async Task GoToEditInventory(int id)
    {
        var vm = (EditInventoryViewModel)_pageViewFactory!.LoadPageViewModel(Enums.PageViewEnum.EditInventory);
        await vm.Init(id);
        CurrentView = vm;
    }
    [RelayCommand]
    private async Task GoToAddInventory()
    {
        var vm = (AddInventoryViewModel)_pageViewFactory!.LoadPageViewModel(Enums.PageViewEnum.AddInventory);
        await vm.Init();
        CurrentView = vm;
    }


}
