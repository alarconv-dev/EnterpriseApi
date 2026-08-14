using Microsoft.EntityFrameworkCore;
using EnterpriseApi.Entities;

namespace EnterpriseApi.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Product> Products { get; set; }
}