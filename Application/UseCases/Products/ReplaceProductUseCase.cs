using Application.DTOs.Product;
using Application.Interfaces;
using Domain.Exceptions;
using Infrastructure.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases.Products
{
    public  class ReplaceProductUseCase
    {
        private readonly IProductRepository _repository;

        private readonly IFileService _fileService;

        public ReplaceProductUseCase(IProductRepository repository,IFileService fileServie)
        {
            _repository = repository;
            _fileService = fileServie;
        }

        public async Task ExecuteAsync(int productId,ReplaceProductRequest request)
        {


            if (request == null)
                throw new ValidationException("Request body is required");


            var product = await _repository.GetByIdAsync(productId);

            if(product == null)
            {
                throw new NotFoundException("Product Not Found");
            }

            string mainImagePath = product.Image;

            if (request.Image != null)
            {
                mainImagePath = await _fileService.UploadAsync(request.Image);
            }

            List<string> imagePaths = product.Images;
            if (request.Images != null && request.Images.Any())
            {
                imagePaths = await _fileService.UploadMultipleAsync(request.Images);
            }

         
            

            product.Replace(
                request.Name,
                request.Price,
                request.OriginalPrice,
                request.Stock,
                request.Category,
                request.Description,
                mainImagePath,
                imagePaths,
                request.Offer,
                request.Rating,
                request.Featured
            );

            await _repository.UpdateAsync(product);
        }
    
    }
}
