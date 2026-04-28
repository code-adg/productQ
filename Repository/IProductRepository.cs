using Assignment_1.Dto;
using Assignment_1.Models;

namespace Assignment_1.Repository;

public interface IProductRepository
{
    Task<List<Products>> GetAllProducts();
    Task<Products?> GetProductById(int id);
    Task AddProduct(Products product);
    Task UpdateProduct(Products product);
    Task DeleteProduct(Products product);
    Task<List<TableDto>> FilterProducts(decimal min, decimal max, string category);
}
