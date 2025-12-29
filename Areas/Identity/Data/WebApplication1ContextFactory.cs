using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace WebApplication1.Data
{
    public class WebApplication1ContextFactory
        : IDesignTimeDbContextFactory<WebApplication1Context>
    {
        public WebApplication1Context CreateDbContext(string[] args)
        {
            IConfiguration configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            var optionsBuilder = new DbContextOptionsBuilder<WebApplication1Context>();

            var connectionString = configuration.GetConnectionString("Apointdate");

            optionsBuilder.UseSqlServer(connectionString);

            return new WebApplication1Context(optionsBuilder.Options);
        }
    }
}
