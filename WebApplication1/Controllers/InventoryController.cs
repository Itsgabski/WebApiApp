using Microsoft.AspNetCore.Mvc;
using WebApplication1.DTOs;
using WebApplication1.Services;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InventoryController(IInventoryService inventory) : ControllerBase
{
    [HttpGet]
    public ActionResult GetProducts()
    {
        var products = inventory.GetProducts();
        return Ok(products);
    }

    [HttpPost]
    public ActionResult CreateProduct(CreateProductDto dto)
    {
        inventory.CreateProduct(dto);
        return Ok();
    }
    [HttpPut("{id}")]
    public ActionResult UpdateProduct(UpdateProductDto dto,int id)
    {
        inventory.UpdateProduct(dto,id);
        return Ok();
    }

    [HttpDelete("{id}")]
    public ActionResult DeleteProduct(int id)
    {
        inventory.DeleteProduct(id);
        return Ok();
    }

    [HttpGet("above-price/{price}")]
    public ActionResult GetProductsAbovePrice(decimal price)
    {
        var products = inventory.GetProductsAbovePrice(price);
        return Ok(products);
    }
}
