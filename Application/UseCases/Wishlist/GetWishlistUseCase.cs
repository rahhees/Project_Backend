using Application.DTOs.Wishlist;
using Application.Interfaces;
using Domain.Exceptions;

public class GetWishlistUseCase
{
    private readonly IWishlistRepository _repository;

    public GetWishlistUseCase(IWishlistRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<WishlistItemResponse>> ExecuteAsync(int userId)
    {
        var products = await _repository.GetWishlistByUserIdAsync(userId);

        return products.Select(p => new WishlistItemResponse
        {
            Id = p.Id,
            Name = p.Name,
            Price = p.Price,
            Category = p.Category,
            Image = p.Image
        }).ToList();
    }
}
