using Microsoft.EntityFrameworkCore;
using RentACar.Core.Entities;

namespace RentACar.DataAccess.Concrete
{
    public class RentACarContext : DbContext
    {
        // Program.cs'den gelen ayarları base'e gönderir
        public RentACarContext(DbContextOptions<RentACarContext> options) : base(options)
        {
        }

        public DbSet<Car> Cars { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<Color> Colors { get; set; }
        public DbSet<Rental> Rentals { get; set; }
    }
}