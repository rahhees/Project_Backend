using Application.Interfaces;
using Domain.Entities;
using Domain.Exceptions;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases.Wishlist
{
    public  class AddWishlistUseCase
    {
        private readonly IUserRepository _userRepo;
        private readonly IProductRepository _productRepo;
        private readonly IWishlistRepository _wishlistRepo;

        public AddWishlistUseCase(
            IUserRepository userRepo,
            IProductRepository productRepo,
            IWishlistRepository wishlistRepository)
        {
            _userRepo = userRepo;
            _productRepo = productRepo;
            _wishlistRepo = wishlistRepository;
        }

        public async Task ExecuteAsync(int userId, int productId)
        {
            var product = await _productRepo.GetByIdAsync(productId);
            if (product == null)
                throw new NotFoundException("Product not found");


            var exists = await _wishlistRepo.ExistsAsync(userId, productId);
            if (exists)
            {
                await _wishlistRepo.RemoveAsync(userId, productId);
                return;
            }

            

            await _wishlistRepo.AddAsync(userId, productId);
        }
    }
}
