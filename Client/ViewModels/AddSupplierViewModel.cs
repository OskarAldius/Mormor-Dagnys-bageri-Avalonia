using System;
using System.Threading.Tasks;
using Client.DTOs;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Entities;
using Core.Interfaces;

namespace Client.ViewModels;

public partial class AddSupplierViewModel : ViewModelBase
{
    private readonly IGenericRepository<Supplier>? _repository;

    [ObservableProperty]
    public partial string Name { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string ContactPerson { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string Address { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string Email { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string Phone { get; set; } = string.Empty;

    public AddSupplierViewModel()
    {

    }

    public AddSupplierViewModel(IGenericRepository<Supplier> repository)
    {
        _repository = repository;
        PageTitle = "Uppdatera leverantör";
    }


    [RelayCommand]
    private async Task Save()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(Name)) return;

            var supplier = new Supplier
            {
                Name = Name,
                ContactPerson = ContactPerson,
                Address = new Address { AddressLine = Address },
                Email = new Email { EmailAddress = Email },
                Phone = new Phone { Number = Phone }
            };

            _repository!.Add(supplier);
            await _repository.SaveAllAsync();

            ClearData();
        }
        catch (Exception)
        {
            Console.WriteLine("Något gick fel.");
        }
    }

    private void ClearData()
    {
        Name = string.Empty;
        ContactPerson = string.Empty;
        Address = string.Empty;
        Email = string.Empty;
        Phone = string.Empty;

    }

}
