using Assignment_1.Dto;
using Assignment_1.Models;
namespace Assignment_1.Manager
{
    public interface IProductManager
    {
        /// <summary>
        /// Create Product
        /// </summary>
        /// <param name="product"></param>
        Task<bool> CreateProduct(Products product);

        /// <summary>
        /// Get Product By Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<Products> GetProductById(int id);
        /// <summary>
        /// Get All Products
        /// </summary>
        /// <returns></returns>
        Task<List<Products>> GetAllProducts();

        /// <summary>
        /// Update Product
        /// </summary>
        /// <param name="product"></param>
        /// <param name="id"></param>
        Task<bool> UpdateProduct(Products product);

        /// <summary>
        /// Delete Product
        /// </summary>
        /// <param name="id"></param>
        Task<bool> DeleteProduct(int id);


        /// <summary>
        /// Filter products by price range and category name.
        /// Returns a joined DTO.
        /// </summary>
        Task<List<TableDto>> FilterProducts(decimal min, decimal max, string category);
    }
}
