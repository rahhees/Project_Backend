using Application.DTOs.Wishlist;
using Application.Interfaces;
using Application.UseCases.Wishlist;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Project.WebAPI.Controllers
{
    [Authorize(Roles = "User")]
    [ApiController]
    [Route("api/wishlist")]
    public class WishlistController : ControllerBase
    {
        private readonly AddWishlistUseCase _add;

        private readonly GetWishlistUseCase _getwishlist;

        private readonly ClearWishlistUseCase _clearWishlist;

        public WishlistController(AddWishlistUseCase add, GetWishlistUseCase getWishlistUseCase, ClearWishlistUseCase clearWishlistUseCase)
        {
            _add = add;
            _getwishlist = getWishlistUseCase;
            _clearWishlist = clearWishlistUseCase;
        }



        [HttpPost("{productId:int}")]

        public async Task<IActionResult> Add(int productId)
        {
            var userId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!
            );

            await _add.ExecuteAsync(userId, productId);
            return Ok(new { status = "success" });
        }

        [HttpGet]
        public async Task<IActionResult> GetWishlist()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var wishlist = await _getwishlist.ExecuteAsync(userId);

            return Ok(ApiResponse<List<WishlistItemResponse>>
                .Success(wishlist, "Wishlist fetched successfully"));
        }

        [HttpDelete("Clear")]

        public async Task<IActionResult> ClearWishlist()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdClaim))
                return Unauthorized();

            int userId = int.Parse(userIdClaim);

            await _clearWishlist.ExecuteAsync(userId);

            return Ok(ApiResponse<string>.Success(
                "Wishlist cleared successfully" ));
        }



    }
}
