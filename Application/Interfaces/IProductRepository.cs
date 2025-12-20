using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IProductRepository
    {
        //get all products
        Task<List<Product>> GetProducts();


        //get product by Id
        Task<Product?> GetByIdAsync(int productId);

        //get product by Category
        Task<List<Product>> GetByCategory(string category);

        //get product by pagination 

        Task<List<Product>> GetPaginatedAsync(int pageNumber, int pageSize);
        Task<int> GetTotalAsync();

        //add items in the products
        Task AddAsync(Product product);
        Task<bool> ExistsByNameAsync(string name);

        //update specific part of the product 

        Task UpdateAsync(Product product);

        //delete product 
 
        Task DeleteAsync(Product product);
        
        //search product based on its query 
        Task<List<Product>> SearchAsync(string query);
      




    }
}
