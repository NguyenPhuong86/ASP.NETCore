using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

public class Bai7_MovieEFCoreContext(DbContextOptions<Bai7_MovieEFCoreContext> options) : IdentityDbContext(options)
{
    public DbSet<Bai7_MovieEFCore.Models.Genre> Genre { get; set; } = default!;
    public DbSet<Bai7_MovieEFCore.Models.Movie> Movie { get; set; } = default!;
}
