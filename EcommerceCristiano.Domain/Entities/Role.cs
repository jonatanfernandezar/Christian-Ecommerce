using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceCristiano.Domain.Entities
{
    public class Role
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public string Name { get; private set; } // Ej: "Admin", "Seller", "Customer"

        // Relación con Users
        public ICollection<User> Users { get; private set; } = new List<User>();

        private Role() { } // EF
        public Role(string name)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
        }
    }
}
