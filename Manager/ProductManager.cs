using Assignment_1.Models;
using Assignment_1.Dto;
using Assignment_1.Repository;

namespace Assignment_1.Manager
{
    public class ProductManager : IProductManager
    {
        private readonly IProductRepository _repository;

        public ProductManager(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> CreateProduct(Products product)
        {
            try
            {
                await _repository.AddProduct(product);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error creating product: ", ex);
            }
        }

        public async Task<Products> GetProductById(int id)
        {
            try
            {
                var p = await _repository.GetProductById(id);
                if (p == null)
                {
                    throw new Exception("Product not found");
                }
                return p;
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving product: ", ex);
            }
        }

        public async Task<List<Products>> GetAllProducts()
        {
            try
            {
                return await _repository.GetAllProducts();
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving products: ", ex);
            }
        }

        public async Task<bool> UpdateProduct(Products product)
        {
            try
            {
                var existingProduct = await _repository.GetProductById(product.Id);
                if (existingProduct == null)
                {
                    throw new Exception("Product not found");
                }
                existingProduct.Name = product.Name;
                existingProduct.CategoryId = product.CategoryId;
                existingProduct.Price = product.Price;
                existingProduct.Stock = product.Stock;
                await _repository.UpdateProduct(existingProduct);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating product: ", ex);
            }
        }

        public async Task<bool> DeleteProduct(int id)
        {
            try
            {
                var product = await _repository.GetProductById(id);
                if (product == null)
                {
                    throw new Exception("Product not found");
                }
                await _repository.DeleteProduct(product);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error deleting product: ",ex);
            }
        }

        public async Task<List<TableDto>> FilterProducts(decimal min, decimal max, string category)
        {
            try
            {
                var result = await _repository.FilterProducts(min, max, category);

                if (!result.Any())
                    throw new Exception("No data found");

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("Error filtering products", ex);
            }
        }
    }
}
