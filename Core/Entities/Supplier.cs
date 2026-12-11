namespace Core.Entities;

public class Supplier : BaseEntity
{
    public required string Name { get; set; }
    public required string ContactPerson { get; set; }
    public int AddressId { get; set; }
    public int EmailId { get; set; }
    public int PhoneId { get; set; }
    public Address Address { get; set; } = null!;
    public Email Email { get; set; } = null!;
    public Phone Phone { get; set; } = null!;
}