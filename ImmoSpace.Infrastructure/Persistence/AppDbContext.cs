using Microsoft.EntityFrameworkCore;
using ImmoSpace.Domain.Entities;

namespace ImmoSpace.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Agency> Agencies => Set<Agency>();
}