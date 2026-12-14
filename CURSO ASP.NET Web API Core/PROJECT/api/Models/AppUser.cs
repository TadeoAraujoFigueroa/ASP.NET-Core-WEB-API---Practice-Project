using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace api.Models
{
    public class AppUser : IdentityUser
    {
        public List<Portfolio> Portfolios { get; } = new List<Portfolio>();

        public static explicit operator AppUser(Task<AppUser?> v)
        {
            throw new NotImplementedException();
        }
    }
}