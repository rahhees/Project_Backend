using Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases.Wishlist
{
    public  class ClearWishlistUseCase
    {
        private readonly IWishlistRepository _repository;

        public ClearWishlistUseCase(IWishlistRepository repository)
        {
            _repository = repository;
        }

        public async Task ExecuteAsync(int userId)
        {
            await _repository.ClearAsync(userId);
        }
    }
}
