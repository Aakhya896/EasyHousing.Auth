using EasyHousing.Auth.Models;
using Microsoft.EntityFrameworkCore;

namespace EasyHousing.Auth.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
}