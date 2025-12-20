using Application.DTOs.Product;
using Application.Interfaces;
using Domain.Entities;

public class GetAllProductsUseCase
{
    private readonly IProductRepository _productRepository;

    public GetAllProductsUseCase(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<List<ProductResponse>> ExecuteAsync()
    {
        var products = await _productRepository.GetProducts();

        return products.Select(p => new ProductResponse
        {
            Id = p.Id,
            Name = p.Name,
            Price = p.Price,
            Stock = p.Stock,
            Category =p.Category,
            Image = p.Image,
            Images = p.Images

        }).ToList();
    }
}
