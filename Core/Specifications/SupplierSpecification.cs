using Core.Entities;

namespace Core.Specifications;

public class SupplierSpecification : BaseSpecification<Supplier>
{
    public SupplierSpecification(string? searchValue, string? sort, int? id = null) : base(c =>
        (id == null || c.Id == id)
        && (string.IsNullOrWhiteSpace(searchValue)
            || c.ContactPerson.ToLower().Contains(searchValue.ToLower())
            || c.Name.ToLower().Contains(searchValue.ToLower())
            || c.Email.EmailAddress.ToLower().Contains(searchValue.ToLower())))
    {
        AddInclude(s => s.Address);
        AddInclude(s => s.Email);
        AddInclude(s => s.Phone);
    }
}
