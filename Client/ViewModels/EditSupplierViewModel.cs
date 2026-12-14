using System;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Entities;
using Core.Interfaces;
using Core.Specifications;

namespace Client.ViewModels;

public partial class EditSupplierViewModel : ViewModelBase
{
    private readonly IGenericRepository<Supplier>? _repository;
    private int _id;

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

    public EditSupplierViewModel() { }

    public EditSupplierViewModel(IGenericRepository<Supplier> repository)
    {
        _repository = repository;
        PageTitle = "Uppdatera leverantör";
    }

    public async Task Init(int id)
    {
        _id = id;
        try
        {
            var supplier = await FindSupplier();
            if (supplier is null) return;

            Name = supplier.Name;
            ContactPerson = supplier.ContactPerson;
            Address = supplier.Address.AddressLine;
            Email = supplier.Email.EmailAddress;
            Phone = supplier.Phone.Number;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private async Task<Supplier?> FindSupplier()
    {
        var result = await _repository!.ListAsync(new SupplierSpecification(null, null, _id));
        return result.FirstOrDefault();
    }


    [RelayCommand]
    private async Task Save()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(Name)) return;

            var supplier = await FindSupplier();
            if (supplier is null) return;

            supplier.Name = Name;
            supplier.ContactPerson = ContactPerson;
            supplier.Address.AddressLine = Address;
            supplier.Email.EmailAddress = Email;
            supplier.Phone.Number = Phone;

            await _repository!.SaveAllAsync();

        }
        catch (Exception)
        {
            Console.WriteLine("Något gick fel.");

        }
    }

}