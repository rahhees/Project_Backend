using Application.DTOs.Product;
using Application.Interfaces;
using Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases.Product
{
    public class GetProductByIdUseCase
    {
        private readonly IProductRepository _repository;

        public GetProductByIdUseCase(IProductRepository repository)
        {
            _repository = repository;
        }
        public async Task<ProductResponse> ExecuteAsync(int productId)
        {
           var product = await _repository.GetByIdAsync(productId);

            if(product == null)
            
                throw new NotFoundException("Product Not Found");
            

            return new ProductResponse
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                Stock = product.Stock

            };
        }
    }
}
