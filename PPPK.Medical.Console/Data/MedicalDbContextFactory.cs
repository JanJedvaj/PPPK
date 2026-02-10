using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace PPPK.Medical.Console.Data
{
    public class MedicalDbContextFactory : IDesignTimeDbContextFactory<MedicalDbContext>
    {
        public MedicalDbContext CreateDbContext(string[] args)
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false)
                .AddEnvironmentVariables()
                .Build();

            var cs = config.GetConnectionString("DefaultConnection");

            var optionsBuilder = new DbContextOptionsBuilder<MedicalDbContext>();
            optionsBuilder.UseNpgsql(cs);

            return new MedicalDbContext(optionsBuilder.Options);
        }
    }
}
