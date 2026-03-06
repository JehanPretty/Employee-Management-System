using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WebsiteAppp.Models;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace WebsiteAppp.Data;

public class WebsiteApppContext : IdentityDbContext<IdentityUser>
{
    public WebsiteApppContext(DbContextOptions<WebsiteApppContext> options)
        : base(options)
    {
    }

    public DbSet<Models.Position> Position { get; set; }
    public DbSet<Company> Company { get; set; }
    public DbSet<Employee> Employee { get; set; }



    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        // Customize the ASP.NET Identity model and override the defaults if needed.
        // For example, you can rename the ASP.NET Identity table names and more.
        // Add your customizations after calling base.OnModelCreating(builder);
    }
}
