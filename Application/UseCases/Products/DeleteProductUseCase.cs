using Application.Interfaces;
using Domain.Exceptions;
using Infrastructure.Services;

namespace Application.UseCases.Products
{
    public class DeleteProductUseCase
    {
        private readonly IProductRepository _repository;
        private readonly IFileService _fileService;

        public DeleteProductUseCase(
            IProductRepository repository,
            IFileService fileService)
        {
            _repository = repository;
            _fileService = fileService;
        }

        public async Task ExecuteAsync(int productId)
        {
            var product = await _repository.GetByIdAsync(productId);

            if (product == null)
                throw new NotFoundException("Product not found");

            if (!string.IsNullOrEmpty(product.Image))
                _fileService.Delete(product.Image);

            if (product.Images != null && product.Images.Any())
            {
                foreach (var img in product.Images)
                    _fileService.Delete(img);
            }

            await _repository.DeleteAsync(product);
        }
    }
}
