namespace BakeryInventory.Data
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Design;

    namespace BakeryInventory.Data
    {
        public class BakeryDbContextFactory : IDesignTimeDbContextFactory<BakeryDbContext>
        {
            public BakeryDbContext CreateDbContext(string[] args)
            {
                var optionsBuilder = new DbContextOptionsBuilder<BakeryDbContext>();
                optionsBuilder.UseSqlServer("Server=DESKTOP-B4UI2CM;Database=BakeryDb;Trusted_Connection=True;TrustServerCertificate=True;");

                return new BakeryDbContext(optionsBuilder.Options);
            }
        }
    }

}
