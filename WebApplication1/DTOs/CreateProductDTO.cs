namespace WebApplication1.DTOs;

public class CreateProductDto
{
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public SupplierDto? Supplier { get; set; }
}