using Assignment_1.Data;
using Assignment_1.Dto;
using Assignment_1.Models;
using Microsoft.EntityFrameworkCore;

namespace Assignment_1.Repository;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<List<Products>> GetAllProducts()
    {
        return _context.Product
            .Include(p => p.Category)
            .ToListAsync();
    }

    public Task<Products?> GetProductById(int id)
    {
        return _context.Product
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task AddProduct(Products product)
    {
        await _context.Product.AddAsync(product);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateProduct(Products product)
    {
        _context.Product.Update(product);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteProduct(Products product)
    {
        _context.Product.Remove(product);
        await _context.SaveChangesAsync();
    }

    public async Task<List<TableDto>> FilterProducts(decimal min, decimal max, string category)
    {
        var normalizedCategory = (category ?? string.Empty).Trim().ToLower();

        return await (
            from p in _context.Product
            join c in _context.Category on p.CategoryId equals c.Id
            where p.Price >= min
                  && p.Price <= max
                  && c.CategoryName.ToLower() == normalizedCategory
            select new TableDto
            {
                Name = p.Name,
                Category = c.CategoryName,
                Price = p.Price
            }
        ).ToListAsync();
    }
}
