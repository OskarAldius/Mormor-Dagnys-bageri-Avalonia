using System;
using Client.Enums;
using Client.Factories;
using Client.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace Client.Helpers;

public static class ServiceColletionExtensions
{
    public static void AddServices(this IServiceCollection collection)
    {
        collection.AddSingleton<MainWindowViewModel>();
        collection.AddSingleton<PageViewFactory>();
        collection.AddTransient<HomeViewModel>();


        collection.AddSingleton<Func<PageViewEnum, ViewModelBase>>(c => name => name switch
       {
           PageViewEnum.Home => c.GetRequiredService<HomeViewModel>(),
           _ => throw new InvalidOperationException()
       });

    }
}
