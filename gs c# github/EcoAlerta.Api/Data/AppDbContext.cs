using EcoAlerta.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EcoAlerta.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<AlertaClimatico> Alertas => Set<AlertaClimatico>();
}