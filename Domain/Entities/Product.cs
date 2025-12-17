namespace Domain.Entities
{
    public class Product
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public decimal Price { get; private set; }
        public int Stock { get; private set; }
        public string Category { get; private set; }

        private Product() { }

        public Product(string name, decimal price, int stock, string category)
        {
       

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Product name is required");

            if (price <= 0)
                throw new ArgumentException("Price must be greater than zero");

            if (stock < 0)
                throw new ArgumentException("Stock cannot be negative");

            if (string.IsNullOrWhiteSpace(category))
                throw new ArgumentException("Category is required");

            Name = name;
            Price = price;
            Stock = stock;
            Category = category;
        }
    }
}
