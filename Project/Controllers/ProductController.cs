using Application.DTOs.Product;
using Application.Interfaces;
using Application.UseCases.Product;
using Application.UseCases.Products;
using Application.UseCases.Wishlist;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using static Application.UseCases.Products.DeleteProductUseCase;


namespace Project.WebAPI.Controllers
{
    [ApiController]
    [Route("api/product")]
    public class ProductController : ControllerBase
    {
        private readonly GetAllProductsUseCase _getAllProducts;

        private readonly GetProductByIdUseCase _getProductById;

        private readonly GetProductByCategory _getProductByCategory;

        private readonly GetPaginatedProducts _getPaginatedProduct;

        private readonly AddWishlistUseCase _addWishlistProduct;

        private readonly CreateProductUseCase _createProductUseCase;

        private readonly ReplaceProductUseCase _replaceProductUseCase;

        private readonly UpdateProductUseCase _updateProductUseCase;

        private readonly DeleteProductUseCase _deleteProductUseCase;

        private readonly SearchProductUseCase _searchProductUseCase;

        //private readonly IProductToCart _addProductToCart;



        public ProductController(GetAllProductsUseCase getAllProducts, GetProductByIdUseCase getProductById,
            GetProductByCategory getProductByCategory, GetPaginatedProducts getPaginatedProducts,
            AddWishlistUseCase addWishlistUseCase, CreateProductUseCase createProductUseCase,ReplaceProductUseCase replaceProductUseCase,
            UpdateProductUseCase updateProductUseCase,DeleteProductUseCase deleteProductUseCase,SearchProductUseCase searchProductUseCase

            )
        {
            _getAllProducts = getAllProducts;
            _getProductById = getProductById;
            _getProductByCategory = getProductByCategory;
            _getPaginatedProduct = getPaginatedProducts;
            _addWishlistProduct = addWishlistUseCase;
            _createProductUseCase = createProductUseCase;
            _replaceProductUseCase = replaceProductUseCase;
            _updateProductUseCase = updateProductUseCase;
            _deleteProductUseCase = deleteProductUseCase;
            _searchProductUseCase = searchProductUseCase;
            //_addProductToCart = addProductToCart;
        }
        [HttpGet]

        public async Task<IActionResult> GetAll()
        {
            var products = await _getAllProducts.ExecuteAsync();
            return Ok(new ApiResponse<List<ProductResponse>>(200, "Success", products));
        }


        //get product by id 

        [HttpGet("{productId:int}")]

        public async Task<IActionResult> GetById(int productId)
        {
            var products = await _getProductById.ExecuteAsync(productId);

            return Ok(new ApiResponse<ProductResponse>(200, "Success", products));
        }

        //get product by category 

        [HttpGet("category/{category}")]

        public async Task<IActionResult> GetByCategory(string category)
        {
            var products = await _getProductByCategory.ExecuteAsync(category);

            return Ok(new ApiResponse<List<ProductResponse>>(200, "Success", products

                ));
        }

        //get product based on the paginated data 

        [HttpGet("Paginated")]

        public async Task<IActionResult> GetPaginated(

            [FromQuery] int pageNumber = 1,
             [FromQuery] int pageSize = 5)
        {
            var result = await _getPaginatedProduct.ExecuteAsync(pageNumber, pageSize);

            return Ok(new ApiResponse<PagedResponse<ProductResponse>>(
                    200, "Success", result
                ));
        }

        //add  a full update on the section 

        
        [HttpPut("{id}")]
        [Authorize(Roles ="Admin")]
        [Consumes("multipart/form-data")]

        public async Task<IActionResult> Replace(int id, [FromForm]ReplaceProductRequest request)
        {
            await _replaceProductUseCase.ExecuteAsync(id, request);
            return Ok(ApiResponse<string>.Success("Product Created"));

        }

       //create a product 


        [HttpPost]
        [Authorize(Roles ="Admin")]
        [Consumes("multipart/form-data")]

        public async Task<IActionResult> Create([FromForm] CreateProductRequest request)
        {
            await _createProductUseCase.ExecuteAsync(request);
            return Ok(new ApiResponse<string>(200, "Product created"));
        }

        //update specific section of the product 

        [HttpPatch("{id}")]
        [Authorize(Roles ="Admin")]
        public async Task<IActionResult> Update( int id,[FromForm] UpdateProductRequest request)
        {
            await _updateProductUseCase.ExecuteAsync(id, request);

            return Ok(ApiResponse<object>.Success("Product updated successfully"));
        }


        [HttpDelete("{id}")]

        public async Task<IActionResult> Delete(int id)
        {
            await _deleteProductUseCase.ExecuteAsync(id);

            return Ok(ApiResponse<object>.Success("Product deleted successfully"));
        }

        [HttpGet("search")]
        [AllowAnonymous]
        public async Task<IActionResult> Search([FromQuery] string query)
        {
            var result = await _searchProductUseCase.ExecuteAsync(query);

            return Ok(ApiResponse<List<ProductSearchResponse>>.Success(
                result, "Products fetched successfully" ));
        }



    }
}
