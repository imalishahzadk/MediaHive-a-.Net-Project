using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MediaHive.Models;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<Media> Media { get; set; }
    public DbSet<Club> Clubs { get; set; }
    public DbSet<ClubMember> ClubMembers { get; set; }
    public DbSet<Rental> Rentals { get; set; }
    public DbSet<Assignment> Assignments { get; set; }
    public DbSet<Discussion> Discussions { get; set; }
    public DbSet<Rating> Ratings { get; set; }




    // We'll add other DbSets as we go
}
