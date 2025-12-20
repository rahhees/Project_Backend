using Application.DTOs.Cart;
using Application.UseCases.Cart;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

[Authorize(Roles ="User")]
[ApiController]
[Route("api/cart")]
public class CartController : ControllerBase
{
    private readonly GetCartItemsUseCase _getCartItems;

    private readonly AddToCartUseCase _addToCart;

    private readonly UpdateCartItemUseCase _updateCartItem;

    private readonly RemoveCartItemUseCase _removeCartItem;

    private readonly ClearCartUseCase _clearCartItem;

    public CartController(GetCartItemsUseCase getCartItemsUseCase,AddToCartUseCase addToCartUseCase,UpdateCartItemUseCase updateCartItemUseCase,
        RemoveCartItemUseCase removeCartItemUseCase,ClearCartUseCase clearCartUseCase)
    {
        _getCartItems = getCartItemsUseCase;
        _addToCart = addToCartUseCase;
        _updateCartItem = updateCartItemUseCase;
        _removeCartItem = removeCartItemUseCase;
        _clearCartItem = clearCartUseCase;
    }

    [HttpGet]
    public async Task<IActionResult> GetCart()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdClaim))
            return Unauthorized();

        int userId = int.Parse(userIdClaim);

        var cart = await _getCartItems.ExecuteAsync(userId);

        return Ok(ApiResponse<List<CartItemResponse>>
            .Success(cart, "Cart items fetched successfully"));
    }

    [HttpPost("{productId:int}")]
    public async Task<IActionResult> AddToCart(int productId)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdClaim))
            return Unauthorized();

        int userId = int.Parse(userIdClaim);

        await _addToCart.ExecuteAsync(userId, productId);

        return Ok(ApiResponse<string>.Success(
            "Product added to cart"
        ));
    }


    [HttpPut("item")]
    public async Task<IActionResult> UpdateCartItem(
       [FromBody] UpdateCartItemRequest request)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdClaim))
            return Unauthorized();

        int userId = int.Parse(userIdClaim);

        await _updateCartItem.ExecuteAsync(userId, request);

        return Ok(ApiResponse<string>.Success(
            "Cart item updated successfully"
        ));
    }

    [HttpDelete("item/{productId:int}")]
    public async Task<IActionResult> RemoveFromCart(int productId)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdClaim))
            return Unauthorized();

        int userId = int.Parse(userIdClaim);

        await _removeCartItem.ExecuteAsync(userId, productId);

        return Ok(ApiResponse<string>.Success(
            "Product removed from cart"
        ));
    }

    [HttpDelete]
    public async Task<IActionResult> ClearCart()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdClaim))
            return Unauthorized();

        int userId = int.Parse(userIdClaim);

        await _clearCartItem.ExecuteAsync(userId);

        return Ok(ApiResponse<string>.Success(
            "Cart cleared successfully"
        ));
    }
}
