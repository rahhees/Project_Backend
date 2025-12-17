using Application.DTOs.Product;
using Application.UseCases.Product;
using Application.UseCases.Wishlist;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using Application.Interfaces;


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

        //private readonly IProductToCart _addProductToCart;



        public ProductController(GetAllProductsUseCase getAllProducts ,GetProductByIdUseCase getProductById,
            GetProductByCategory getProductByCategory ,GetPaginatedProducts getPaginatedProducts ,
            AddWishlistUseCase addWishlistUseCase)
        {
            _getAllProducts = getAllProducts;
            _getProductById = getProductById;
            _getProductByCategory = getProductByCategory;
            _getPaginatedProduct = getPaginatedProducts;
            _addWishlistProduct = addWishlistUseCase;
            //_addProductToCart = addProductToCart;
        }
        [HttpGet]

        public async Task <IActionResult> GetAll()
        {
            var products = await _getAllProducts.ExecuteAsync();
            return Ok(new ApiResponse<List<ProductResponse>>(200, "Success", products));
        }
        [HttpGet("{productId:int}")]

        public async Task <IActionResult> GetById(int ProductId)
        {
            var products = await _getProductById.ExecuteAsync(ProductId);

            return Ok(new ApiResponse<ProductResponse>(200, "Success", products ));
        }

        [HttpGet("category/{category}")]

        public async Task<IActionResult> GetByCategory(string category)
        {
            var products = await _getProductByCategory.ExecuteAsync(category);

            return Ok(new ApiResponse<List<ProductResponse>>(200,"Success", products

                ));
        }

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



        //[Route("cart/{productId}")]

        //public async Task<IActionResult> AddToCart(Guid productId)
        //{
        //    var userId = Guid.Parse(User.FindFirst("sub")!.Value);

        //    await _addProductToCart.ExecuteAsync(userId, productId);

        //    return Ok(new { status = "Success" });
        //}



    }
}
