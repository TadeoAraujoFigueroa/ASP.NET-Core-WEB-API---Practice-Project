using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace api.Data
{
    public class ApplicationDBContext : IdentityDbContext<AppUser>
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> dbContextOptions) : base(dbContextOptions)
        {
            
        }


        public DbSet<Stock> Stocks { get; set; }

        public DbSet<Comment> Comments { get; set; }

        public DbSet<Portfolio> Portfolios { get; set; }

        //REGISTRAMOS LOS ROLES DEL SISTEMA
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            
            //Establecemos la clave primaria compuesta para la entidad Portfolio, que está formada por las propiedades AppUserId y StockId. Esto asegura que cada combinación de usuario y acción sea única en la tabla Portfolios.
            builder.Entity<Portfolio>().HasKey(p => new { p.AppUserId, p.StockId });
            //Establecemos la relación entre la entidad Portfolio y la entidad AppUser. Cada Portfolio tiene un AppUser asociado, y cada AppUser puede tener múltiples Portfolios. La clave foránea se establece en la propiedad AppUserId de Portfolio.
            builder.Entity<Portfolio>()
                .HasOne(u => u.AppUser)
                .WithMany(u => u.Portfolios)
                .HasForeignKey(p => p.AppUserId);
            builder.Entity<Portfolio>()
                .HasOne(u => u.Stock)
                .WithMany(u => u.Portfolios)
                .HasForeignKey(p => p.StockId);

            List<IdentityRole> roles = new List<IdentityRole>
            {
                new IdentityRole
                {
                    Id = "1",
                    Name = "User",
                    NormalizedName = "USER",
                    ConcurrencyStamp = "USER-ROLE-STAMP"
                },

                new IdentityRole
                {
                    Id = "2",
                    Name = "Admin",
                    NormalizedName = "ADMIN",
                    ConcurrencyStamp = "ADMIN-ROLE-STAMP"
                },

            };

            builder.Entity<IdentityRole>().HasData(roles);
        }
    }
}