using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using TechChallangeSub.Shared.Entities;

namespace TechChallangeSub.Shared.Context
{
    public class ApplicationDbContext : DbContext, IApplicationDbContext
    {
        private readonly string? _connString;

        public ApplicationDbContext() { }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
            IConfiguration configuration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json")
                .Build();

            _connString = configuration.GetConnectionString("TechChallenge")
                ?? throw new Exception("String de conexão não informada");
        }

        public ApplicationDbContext(string connString) { _connString = connString; }


        #region DbSet
        public DbSet<Contact> Contacts { get; set; }
        #endregion

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
                optionsBuilder.UseSqlServer(_connString);
        }
    }
}
