using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceCristiano.Application.DTOS.Auth
{
    public class AuthResponse
    {
        public string Token { get; set; }
        public string Role { get; set; }
        public Guid UserId { get; set; }
    }
}
