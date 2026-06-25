using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Domain;
using WebApplication1.DTOs;

namespace WebApplication1.Services;

public class InventoryService(AppDbContext context) : IInventoryService
{
    public void CreateProduct(CreateProductDto dto)
        {
            var product = new Product
            {
                Name = dto.Name,
                Price = dto.Price,
                Stock = dto.Stock,
                Supplier = dto.Supplier == null ? null : new Supplier
                {
                    Address = dto.Supplier.Address,
                    Name = dto.Supplier.Name
                }
            };

            context.Products.Add(product);
            context.SaveChanges();
        }


        public void DeleteProduct(int id)
        {
            var product = context.Products.FirstOrDefault(p => p.Id == id);
            if (product != null)
            {
                context.Products.Remove(product);
            }
            context.SaveChanges();
        }

        public List<GetProductsDto> GetProducts()
        {
            return context.Products
                .Select(p => new GetProductsDto
                {
                    Name = p.Name,
                    Price = p.Price,
                    Stock = p.Stock,
                    Supplier = p.Supplier != null ? new SupplierDto
                    {
                        Name = p.Supplier.Name,
                        Address = p.Supplier.Address
                    } : null
                }).ToList();
            
        }

        public List<GetProductsDto> GetProductsAbovePrice(decimal price)
        {
            return context.Products
                 .Where(p => p.Price > price)
                 .Select(p => new GetProductsDto
                 {
                     Name = p.Name,
                     Price = p.Price,
                     Stock = p.Stock,
                     Supplier = p.Supplier != null ? new SupplierDto
                     {
                         Name = p.Supplier.Name,
                         Address = p.Supplier.Address
                     } : null
                 }).ToList();

        }

        public void UpdateProduct(UpdateProductDto dto, int id)
        {
            var product = context.Products.Include(product => product.Supplier).FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                throw new Exception("Product not found");
            }
            product.Name = dto.Name;
            product.Price = dto.Price;
            product.Stock = dto.Stock;
            if (dto.Supplier != null)
            {
                if (product.Supplier == null)
                    product.Supplier = new Supplier();

                product.Supplier.Name = dto.Supplier.Name;
                product.Supplier.Address = dto.Supplier.Address;
            }
            context.SaveChanges();
        }
    }
