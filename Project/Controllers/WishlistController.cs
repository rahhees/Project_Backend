using Application.Interfaces;
using Application.UseCases.Wishlist;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Project.WebAPI.Controllers
{
    [Authorize(Roles ="User")]
    [ApiController]
    [Route("api/wishlist")]
    public class WishlistController : ControllerBase
    {
        private readonly AddWishlistUseCase _add;

        public WishlistController(AddWishlistUseCase add)
        {
            _add = add;
        }

        [HttpPost("{productId}")]

        public async Task <IActionResult> Add(int productId)
        {
            var userId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!
            );

            await _add.ExecuteAsync(userId, productId);
            return Ok(new { status = "success" });
        }
    }
}
