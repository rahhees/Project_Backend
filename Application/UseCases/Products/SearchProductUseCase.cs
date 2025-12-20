using Application.DTOs.Product;
using Application.Interfaces;
using Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases.Products
{
    public  class SearchProductUseCase
    {
        private readonly IProductRepository _repository;

        public SearchProductUseCase(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<ProductSearchResponse>> ExecuteAsync(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                throw new ValidationException("Search string is required");

            var products = await _repository.SearchAsync(query);

            if (!products.Any())
                throw new NotFoundException("No products found");

            return products.Select(p => new ProductSearchResponse
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Category = p.Category,
                Image = p.Image
            }).ToList();
        }
    }
}

