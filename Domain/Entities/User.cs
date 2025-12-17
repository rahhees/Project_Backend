using Domain.Common;
using Domain.Enums;

namespace Domain.Entities
{
    public class User : BaseEntity
    {
     // For EF Core

        protected User() { }

        public User(string name, string email, string passwordHash, Roles role = Roles.User)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be empty");

            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email cannot be empty");

            if (string.IsNullOrWhiteSpace(passwordHash))
                throw new ArgumentException("PasswordHash cannot be empty");

            Name = name;
            Email = email.Trim().ToLower();
            PasswordHash = passwordHash;
            Role = role;
            IsBlocked = false;
        }

        public string Name { get; private set; }
        public string Email { get; private set; }
        public string PasswordHash { get; private set; }
        public Roles Role { get; private set; }
        public bool IsBlocked { get; private set; }

        public string? RefreshToken { get; private set; }
        public DateTime? RefreshTokenExpiryTime { get; private set; }

        //private readonly List<CartItem> _cart = new();
        //public IReadOnlyCollection<CartItem> Cart => _cart.AsReadOnly();

        // 🔹 Cart Behavior (Business Rules)
        //public void AddToCart(Guid productId, int quantity)
        //{
        //    if (_cart.Any(c => c.ProductId == productId))
        //        throw new InvalidOperationException("Product already exists in cart");

        //    _cart.Add(new CartItem(productId, quantity));
        //}

        //public void RemoveFromCart(Guid productId)
        //{
        //    var item = _cart.FirstOrDefault(c => c.ProductId == productId);
        //    if (item == null)
        //        throw new InvalidOperationException("Product not found in cart");

        //    _cart.Remove(item);
        //}

        //public void ClearCart() => _cart.Clear();


        public void Block() => IsBlocked = true;
        public void Unblock() => IsBlocked = false;

        public void ChangeRole(Roles role) => Role = role;

        public void UpdatePassword(string passwordHash)
        {
            PasswordHash = passwordHash;
        }

        public void SetRefreshToken(string token, DateTime expiry)
        {
            RefreshToken = token;
            RefreshTokenExpiryTime = expiry;
        }
    }

   
}
