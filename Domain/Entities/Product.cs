using Domain.Common;

namespace Domain.Entities
{
    public class Product : BaseEntity
    {

        public string Name { get; private set; }
        public decimal Price { get; private set; }
        public string Category { get; private set; }

        public string Description { get; private set; }

        public string Image { get; private set; }

        public List<string> Images { get; private set; }

        public string Offer { get; private set; }

        public int Rating { get; private set; }

        public decimal OriginalPrice { get; private set; }

        public bool Featured { get; private set; }

        public int Stock { get; private set; }

        private Product() { }



        public Product(string name, decimal price, int stock, string category, string description,
            string image, List<string> images, string offer, int rating, decimal originalPrice,
            bool featured)
        {


            Replace(name, price, originalPrice, stock, category, description, image, images, offer, rating, featured);

        }

        public void Replace(string name, decimal price, decimal originalPrice, int stock, string category, string description, string image,
            List<string> images, string offer, int rating, bool featured)
        {

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Product name is required");

            if (price <= 0)
                throw new ArgumentException("Price Cannot Be Negative");

            if (stock < 0)
                throw new ArgumentException("Stock cannot be negative");

            if (string.IsNullOrWhiteSpace(category))
                throw new ArgumentException("Category is required");

            if (rating < 0 || rating > 5)
                throw new ArgumentException("Rating must be between 0 and 5");

            Name = name.Trim();
            Price = price;
            OriginalPrice = originalPrice;
            Stock = stock;
            Category = category.Trim();
            Description = description;
            Image = image;
            Offer = offer;
            Rating = rating;
            Featured = featured;
            Images = images ?? new List<string>();
        }

        public void Update(
    string? name,
    decimal? price,
    int? stock,
    string? category,
    string? image,
    List<string>? images,
    string? offer,
    bool? featured)
        {
            if (name != null)
                Name = name.Trim();

            if (price.HasValue)
            {
                if (price <= 0)
                    throw new ArgumentException("Price must be greater than zero");
                Price = price.Value;
            }

            if (stock.HasValue)
            {
                if (stock < 0)
                    throw new ArgumentException("Stock cannot be negative");
                Stock = stock.Value;
            }

            if (category != null)
                Category = category.Trim();

            if (image != null)
                Image = image;

            if (images != null)
                Images = images;

            if (offer != null)
                Offer = offer;

            if (featured.HasValue)
                Featured = featured.Value;
        }
    }
}
        
    

