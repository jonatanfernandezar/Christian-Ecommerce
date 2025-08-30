using System;

namespace EcommerceCristiano.Domain.Entities
{
    public class Product
    {
        public Guid Id { get; private set; } = Guid.NewGuid();

        // FKs
        public Guid SellerProfileId { get; private set; }
        public Guid CategoryId { get; private set; }

        // Propiedades
        public string Name { get; private set; }
        public string Description { get; private set; }
        public decimal Price { get; private set; }
        public int Stock { get; private set; }

        // Navegaciones
        public SellerProfile SellerProfile { get; private set; }
        public Category Category { get; private set; }

        // Constructor privado para EF
        private Product() { }

        // Constructor principal
        public Product(SellerProfile sellerProfile, Category category, string name, string description, decimal price, int stock)
        {
            SellerProfile = sellerProfile ?? throw new ArgumentNullException(nameof(sellerProfile));
            SellerProfileId = sellerProfile.Id;

            Category = category ?? throw new ArgumentNullException(nameof(category));
            CategoryId = category.Id;

            Name = name;
            Description = description;
            Price = price;
            Stock = stock;
        }

        // Método para actualizar producto
        public void Update(SellerProfile sellerProfile, Category category, string name, string description, decimal price, int stock)
        {
            SellerProfile = sellerProfile ?? throw new ArgumentNullException(nameof(sellerProfile));
            SellerProfileId = sellerProfile.Id;

            Category = category ?? throw new ArgumentNullException(nameof(category));
            CategoryId = category.Id;

            Name = name;
            Description = description;
            Price = price;
            Stock = stock;
        }
    }
}
