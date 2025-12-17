//using Application.Interfaces;
//using Domain.Exceptions;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Application.UseCases.Cart
//{
//    public  class AddProductToCart :IProductToCart
//    {
//        private readonly IUserRepository _userRepo;
//        private readonly IProductRepository _productRepo;

//        public AddProductToCart(IUserRepository userRepository,IProductRepository productRepository)
//        {
//            _userRepo = userRepository;
//            _productRepo = productRepository;
//        }

//        public async Task ExecuteAsync(Guid userId,Guid productId)
//        {
//            var user = await _userRepo.GetByIdAsync(userId)
//                    ?? throw new NotFoundException("User Not Found");

//            var product = await _productRepo.GetByIdAsync(productId)
//                        ?? throw new NotFoundException("Product Not Found");

//            if (product.Stock <= 0)
//                throw new DomainException("Product out of stock");

//            user.AddToCart(productId, 1);

//            await _userRepo.UpdateAsync(user);

//        }
//    }
//}
