namespace ECommerce.Entities;

public class Category : BaseEntity
{
    public required string CategoryName { get; set; }
    public string? Description { get; set; }

    public ICollection<Product> Products { get; set; } = new HashSet<Product>();

}
