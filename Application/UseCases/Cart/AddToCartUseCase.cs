using Application.Interfaces;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases.Cart
{
    public class AddToCartUseCase 
    {
        private readonly ICartRepository _cartRepository;

        public AddToCartUseCase(ICartRepository cartRepository)
        {
            _cartRepository = cartRepository;
        }

        public async Task ExecuteAsync(int userId, int productId)
        {
            var cartItem = await _cartRepository.GetAsync(userId, productId);


            if (cartItem == null)
            {
                var newCart = new CartEntity(userId, productId, quantity: 1);
                await _cartRepository.AddAsync(newCart);
            }
            else
            {
                cartItem.UpdateQuantity(cartItem.Quantity + 1);
                await _cartRepository.UpdateAsync(cartItem);
            }
        }
    }
}

