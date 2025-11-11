using Microsoft.EntityFrameworkCore;
using EcommerceWebApi.Models;

namespace EcommerceWebApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Example entity
    public DbSet<User> Users { get; set; } = null!;
}
