using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceCristiano.Domain.Entities
{
    public class User
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public string Name { get; private set; }
        public string LastName { get; private set; }
        public string Email { get; private set; } // podríamos usar ValueObject Email
        public string PasswordHash { get; private set; }
        public Enums.UserRole Role { get; private set; }

        // Navegación opcional a SellerProfile
        public SellerProfile? SellerProfile { get; private set; }
        private User() { } // requerido por EF

        public User(string name, string lastName, string email, string passwordHash, Enums.UserRole role)
        {
            Name = name;
            LastName = lastName;
            Email = email;
            PasswordHash = passwordHash;
            Role = role;
        }

        public void UpdateProfile(string name, string lastName)
        {
            Name = name;
            LastName = lastName;
        }
    }
}
