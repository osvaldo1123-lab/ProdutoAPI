using Microsoft.EntityFrameworkCore;
using ApiDotnet.Models;

namespace ApiDotnet.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Produto> Produtos => Set<Produto>();
}
