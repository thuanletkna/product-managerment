using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace ProductManagement.Data
{
    public class ProductManagementContextFactory : IDesignTimeDbContextFactory<ProductManagementContext>
    {
        public ProductManagementContext CreateDbContext(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                 .SetBasePath(Directory.GetCurrentDirectory())
                 .AddJsonFile("appsettings.json")
                 .Build();
            var builder = new DbContextOptionsBuilder<ProductManagementContext>();
            builder.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            return new ProductManagementContext(builder.Options);
        }
    }
}
