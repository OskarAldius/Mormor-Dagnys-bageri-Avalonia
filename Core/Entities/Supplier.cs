namespace Core.Entities;

public class Supplier : BaseEntity
{
    public required string Name { get; set; }
    public required string ContactPerson { get; set; }
    public required string Phone { get; set; }
    public required string Email { get; set; }

    //Vet inte än om address
}
