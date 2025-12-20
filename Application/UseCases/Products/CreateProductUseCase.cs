using Application.DTOs.Product;
using Application.Interfaces;
using Domain.Entities;

public class CreateProductUseCase
{

    private readonly IProductRepository _repo;
    private readonly ImageStorageService _imageService;

    public CreateProductUseCase(
        IProductRepository repo,
        ImageStorageService imageService)
    {
        _repo = repo;
        _imageService = imageService;
    }

    public async Task ExecuteAsync(CreateProductRequest request)
    {
        if (await _repo.ExistsByNameAsync(request.Name))
            throw new InvalidOperationException("Product already exists");

        var imageUrl = request.Image != null
            ? await _imageService.UploadAsync(request.Image)
            : null;

        var imageUrls = new List<string>();
        if (request.Images != null)
        {
            foreach (var img in request.Images)
                imageUrls.Add(await _imageService.UploadAsync(img));
        }

        var product = new Product(
            name: request.Name,
            price: request.Price,
            stock: request.Stock,
            category: request.Category,
            description:request.Description,
            image: imageUrl,
            images: imageUrls,
            offer: request.Offer,
            originalPrice: request.OriginalPrice,
            rating: request.Rating,
            featured: request.Featured
        );

        await _repo.AddAsync(product);
    }

}