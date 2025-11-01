using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Models;


namespace Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {

                var config = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("jsconfig1.json", optional: false, reloadOnChange: true)
                    .Build();

                var connectionString = config.GetConnectionString("Constr");

                optionsBuilder.UseSqlServer(connectionString);
            }
        }
    }
}
