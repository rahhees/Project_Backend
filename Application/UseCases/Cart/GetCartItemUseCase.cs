using Application.DTOs.Cart;
using Application.Interfaces;

public class GetCartItemsUseCase
{
    private readonly ICartRepository _repository;

    public GetCartItemsUseCase(ICartRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<CartItemResponse>> ExecuteAsync(int userId)
    {
        var cartItems = await _repository.GetCartByUserIdAsync(userId);

        return cartItems.Select(c => new CartItemResponse
        {
            ProductId = c.ProductId,
            Name = c.Product.Name,
            Price = c.Product.Price,
            Image = c.Product.Image,
            Quantity = c.Quantity,
            TotalPrice = c.Product.Price * c.Quantity
        }).ToList();
    }
}