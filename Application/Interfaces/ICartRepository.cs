using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public  interface ICartRepository
    {
        Task<List<CartEntity>> GetCartByUserIdAsync(int userId);
        Task AddAsync(CartEntity cart);
        Task UpdateAsync(CartEntity cart);

        Task<CartEntity?> GetAsync(int userId,int productId);


        Task RemoveAsync(CartEntity cart);

        Task ClearAsync(int userId);
    }
}

