using Application.DTOs.Cart;
using Application.Interfaces;
using Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases.Cart
{
    public class UpdateCartItemUseCase
    {
        private readonly ICartRepository _cartRepository;

        public UpdateCartItemUseCase(ICartRepository cartRepository)
        {
            _cartRepository = cartRepository;
        }

        public async Task ExecuteAsync(int userId, UpdateCartItemRequest request)
        {
            var cartItem = await _cartRepository.GetAsync(userId, request.ProductId);

            if (cartItem == null)
                throw new NotFoundException("Cart item not found");

            cartItem.UpdateQuantity(request.Quantity);

            await _cartRepository.UpdateAsync(cartItem);
        }
    }
}
