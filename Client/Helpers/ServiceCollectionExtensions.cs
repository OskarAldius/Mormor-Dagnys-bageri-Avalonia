using System;
using Client.Enums;
using Client.Factories;
using Client.ViewModels;
using Core.Interfaces;
using Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Client.Helpers;

public static class ServiceCollectionExtensions
{
    public static void AddServices(this IServiceCollection collection)
    {
        collection.AddSingleton<MainWindowViewModel>();
        collection.AddSingleton<PageViewFactory>();
        collection.AddTransient<HomeViewModel>();
        collection.AddTransient<InventoryViewModel>();
        collection.AddTransient<SupplierViewModel>();
        collection.AddTransient<PurchaseViewModel>();
        collection.AddTransient<RecipeViewModel>();
        collection.AddTransient<EditSupplierViewModel>();
        collection.AddTransient<AddSupplierViewModel>();
        collection.AddTransient<EditInventoryViewModel>();
        collection.AddTransient<AddInventoryViewModel>();
        collection.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));


        collection.AddSingleton<Func<PageViewEnum, ViewModelBase>>(c => name => name switch
       {
           PageViewEnum.Home => c.GetRequiredService<HomeViewModel>(),
           PageViewEnum.Inventory => c.GetRequiredService<InventoryViewModel>(),
           PageViewEnum.Supplier => c.GetRequiredService<SupplierViewModel>(),
           PageViewEnum.Purchase => c.GetRequiredService<PurchaseViewModel>(),
           PageViewEnum.Recipe => c.GetRequiredService<RecipeViewModel>(),
           PageViewEnum.EditSupplier => c.GetRequiredService<EditSupplierViewModel>(),
           PageViewEnum.AddSupplier => c.GetRequiredService<AddSupplierViewModel>(),
           PageViewEnum.EditInventory => c.GetRequiredService<EditInventoryViewModel>(),
           PageViewEnum.AddInventory => c.GetRequiredService<AddInventoryViewModel>(),
           _ => throw new InvalidOperationException()
       });

    }
}
