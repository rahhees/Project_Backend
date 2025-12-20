using Application.DTOs.Product;
using Application.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases.Product
{
    public  class GetProductByCategory
    {
        private readonly IProductRepository _repository;

        public GetProductByCategory(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<ProductResponse>>ExecuteAsync (string Category)
        {
            if (string.IsNullOrWhiteSpace(Category))
            
                throw new ValidationException("Category is Required");

                var product = await _repository.GetByCategory(Category);

                return product.Select(p => new ProductResponse
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    Stock = p.Stock,
                    Category =p.Category
                }).ToList();

            
        }  

    }
}
