using Application.DTOs.Product;
using Application.Interfaces;
using Domain.Exceptions;
using Infrastructure.Services;

public class UpdateProductUseCase
{
    private readonly IProductRepository _repository;
    private readonly IFileService _fileService;

    public UpdateProductUseCase(IProductRepository repository,IFileService fileService)
    {
        _repository = repository;
        _fileService = fileService;
    }

    public async Task ExecuteAsync(int productId, UpdateProductRequest request)
    {
        var product = await _repository.GetByIdAsync(productId);

        if (product == null)
            throw new NotFoundException("Product not found");

        string? imagePath = null;
        if (request.Image != null)
            imagePath = await _fileService.UploadAsync(request.Image);

        List<string>? imagePaths = null;
        if (request.Images != null && request.Images.Any())
            imagePaths = await _fileService.UploadMultipleAsync(request.Images);

        product.Update( request.Name, request.Price, request.Stock, request.Category, imagePath, imagePaths, request.Offer, request.Featured);

        await _repository.UpdateAsync(product);
    }
}
