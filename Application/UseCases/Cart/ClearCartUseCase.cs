using Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases.Cart
{
    public class ClearCartUseCase
    {
        private readonly ICartRepository _cartRepository;

        public ClearCartUseCase(ICartRepository cartRepository)
        {
            _cartRepository = cartRepository;
        }

        public async Task ExecuteAsync(int userId)
        {
            await _cartRepository.ClearAsync(userId);
        }
    }
}

