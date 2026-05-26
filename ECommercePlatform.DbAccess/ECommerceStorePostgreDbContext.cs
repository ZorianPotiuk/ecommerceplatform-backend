using ECommercePlatform.DbAccess.Entities.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace ECommercePlatform.DbAccess;

public sealed class ECommerceStorePostgreDbContext : DbContext
{
    private readonly IConfiguration _configuration;

    internal DbSet<UserEntity> Users => Set<UserEntity>();
    internal DbSet<OrderEntity> Orders => Set<OrderEntity>();
    internal DbSet<ProductEntity> Products => Set<ProductEntity>();
    internal DbSet<BookEntity> Books => Set<BookEntity>();
    internal DbSet<ProductReservationEntity> ProductReservations => Set<ProductReservationEntity>();
    internal DbSet<FailedOrderFinalizationEntity> FailedOrderFinalizations => Set<FailedOrderFinalizationEntity>();

    public ECommerceStorePostgreDbContext(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var configurationString = _configuration?.GetConnectionString("ECommerceStoreConnectionString");

        if (string.IsNullOrWhiteSpace(configurationString))
            throw new InvalidOperationException("Connection string 'ECommerceStoreConnectionString' was not found.");

        optionsBuilder.UseNpgsql(configurationString);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    => modelBuilder.ApplyConfigurationsFromAssembly(typeof(ECommerceStorePostgreDbContext).Assembly);

}