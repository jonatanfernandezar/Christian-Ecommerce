using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceCristiano.Domain.Entities
{
    public class SellerProfile
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public string StoreName { get; private set; }
        public string Description { get; private set; }
        public string ContactEmail { get; private set; }
        public string PhoneNumber { get; private set; }
        public string Address { get; private set; }
        public User User { get; private set; } // navegación a User                                               // Navegación a Products
        public ICollection<Product> Products { get; private set; } = new List<Product>();

        private SellerProfile() { } // requerido por EF

        public SellerProfile(string storeName, string description, string contactEmail, string phoneNumber, string address, User user)
        {
            StoreName = storeName;
            Description = description;
            ContactEmail = contactEmail;
            PhoneNumber = phoneNumber;
            Address = address;
            User = user ?? throw new ArgumentNullException(nameof(user));
        }
    }
}
