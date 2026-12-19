using Core.Entities;

namespace Core.Specifications;

public class SupplierSpecification : BaseSpecification<Supplier>
{
    public SupplierSpecification(string? searchValue, int? id = null) : base(supplier =>
        (id == null || supplier.Id == id)
        && (string.IsNullOrWhiteSpace(searchValue)
            || supplier.ContactPerson.ToLower().Contains(searchValue.ToLower())
            || supplier.Name.ToLower().Contains(searchValue.ToLower())
            || supplier.Email.EmailAddress.ToLower().Contains(searchValue.ToLower())))
    {
        AddInclude(supplier => supplier.Address);
        AddInclude(supplier => supplier.Email);
        AddInclude(supplier => supplier.Phone);
    }
}