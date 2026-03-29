using Microsoft.EntityFrameworkCore;
using SmartCRM.Api.Models;
namespace SmartCRM.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<User> Users { get; set; }
        public DbSet<UserOtp> UserOtps { get; set; } = null!;
        public DbSet<Lead> Leads { get; set; }
    }
}