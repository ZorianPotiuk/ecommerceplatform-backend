using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace ECommercePlatform.DbAccess;

public sealed class ECommerceStorePostgreDbContext : DbContext
{
    private readonly IConfiguration _configuration;

    public ECommerceStorePostgreDbContext(){}

    public ECommerceStorePostgreDbContext(DbContextOptions<ECommerceStorePostgreDbContext> options , IConfiguration configuration)
        :base(options)
    {
        _configuration = configuration;
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (optionsBuilder.IsConfigured) return;

        var cs = _configuration?.GetConnectionString("EcomerceStore");

        if (string.IsNullOrWhiteSpace(cs))
            return;

        optionsBuilder.UseNpgsql(cs);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    => modelBuilder.ApplyConfigurationsFromAssembly(typeof(ECommerceStorePostgreDbContext).Assembly);

}