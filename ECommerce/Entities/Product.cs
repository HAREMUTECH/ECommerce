namespace ECommerce.Entities;

public class Product : BaseEntity
{
    public required string ProductName { get; set; }
    public decimal CostPrice { get; set; }
    public decimal SellingPrice { get; set; }
    public int Stock { get; set; }
    public Guid CategoryId { get; set; } 
    public Category Category { get; set; } = null!;
}