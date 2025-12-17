using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public  interface IProductRepository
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




    }
}
