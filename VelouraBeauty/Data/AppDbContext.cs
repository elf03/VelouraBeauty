using Microsoft.EntityFrameworkCore;
using VelouraBeauty.Models;

namespace VelouraBeauty.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<MakeupProduct> MakeupProducts { get; set; }
    public DbSet<MakeupTutorial> MakeupTutorials { get; set; }
}
