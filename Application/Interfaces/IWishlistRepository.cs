using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public  interface IWishlistRepository
    {
        Task AddAsync(int userId,int ProductId);
        Task<bool> ExistsAsync(int userId, int productId);

        Task RemoveAsync(int userId, int productId);

        Task<List<Product>> GetWishlistByUserIdAsync(int userId);

        Task ClearAsync(int userId);
    }
}
