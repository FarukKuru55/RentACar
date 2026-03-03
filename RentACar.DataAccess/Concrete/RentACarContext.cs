using Microsoft.EntityFrameworkCore;
using RentACar.Core.Entities;

namespace RentACar.DataAccess.Concrete
{
    public class RentACarContext : DbContext
    {
        public RentACarContext(DbContextOptions<RentACarContext> options) : base(options)
        {
        }

        public DbSet<Car> Cars { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Brand> Brands { get; set; } // Markalar tablosu
        public DbSet<Color> Colors { get; set; } // Renkler tablosu
        public DbSet<Rental> Rentals { get; set; } //Kiralama tablosu
    }
}