using WebApplication1.DTOs;

namespace WebApplication1.Services;

public interface IInventoryService
{
    List<GetProductsDto> GetProducts();
    void CreateProduct(CreateProductDto dto);
    void UpdateProduct(UpdateProductDto dto, int id);
    void DeleteProduct(int id);
    List<GetProductsDto> GetProductsAbovePrice(decimal price);
}