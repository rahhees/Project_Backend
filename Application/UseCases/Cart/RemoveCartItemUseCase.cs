using Application.Interfaces;
using Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases.Cart
{
    public  class RemoveCartItemUseCase
    {
        private readonly ICartRepository _cartRepository;

        public RemoveCartItemUseCase(ICartRepository cartRepository)
        {
            _cartRepository = cartRepository;
        }

        public async Task ExecuteAsync(int userId,int productId)
        {
            var cartItem = await _cartRepository.GetAsync(userId, productId);

            if (cartItem == null)
                throw new NotFoundException("Cart item not found");

            await _cartRepository.RemoveAsync(cartItem);
        }
    }
}
