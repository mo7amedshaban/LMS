using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using my_api.Models;

namespace my_api.Data;

public class AppDbContext : IdentityDbContext<AppUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Student> Students { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; } // add DbSet for RefreshToken

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<AppUser>().ToTable("Users", "Security");

        builder.Entity<IdentityRole>().ToTable("Roles", "Security");

        builder.Entity<IdentityUserRole<string>>().ToTable("UserRoles", "Security");

        builder.Entity<IdentityUserClaim<string>>().ToTable("UserClaims", "Security");

        builder.Entity<IdentityUserLogin<string>>().ToTable("UserLogins", "Security");

        builder.Entity<IdentityRoleClaim<string>>().ToTable("RoleClaims", "Security");

        builder.Entity<IdentityUserToken<string>>().ToTable("UserTokens", "Security");


        // seed function
        SeedData(builder);
        // seed Roles function
        SeedRoles(builder);

        // configure RefreshToken entity and relationship
        builder.Entity<RefreshToken>(b =>
        {
            b.HasKey(t => t.Id);
            b.Property(t => t.Token).IsRequired();
            b.HasOne(t => t.AppUser)
             .WithMany(u => u.RefreshTokens)
             .HasForeignKey(t => t.AppUserId)
             .IsRequired()
             .OnDelete(DeleteBehavior.Cascade);
        });
    }


    private void SeedData(ModelBuilder builder)
    {
        var students = new List<Student>
        {
            new()
            {
                StudentId = 1,
                Name = "John Doe",
                Age = 20,
                Address = "123 Main St, Cairo",
                Image = "student1.jpg"
            },
            new()
            {
                StudentId = 2,
                Name = "Jane Smith",
                Age = 21,
                Address = "456 Side Rd, Giza",
                Image = "student2.jpg"
            }
        };
        var departments = new List<Department>
        {
            new()
            {
                DepartmentId = 1,
                Name = "Software Engineering",
                Manager = "Dr. Samer",
                Location = "Building B"
            },
            new()
            {
                DepartmentId = 2,
                Name = "Network Systems",
                Manager = "Eng. Leila",
                Location = "Building C"
            }
        };


        //

        builder.Entity<Department>().HasData(departments);
        builder.Entity<Student>().HasData(students);
    }

    private void SeedRoles(ModelBuilder builder)
    {
        builder.Entity<IdentityRole>().HasData(
            new IdentityRole("User")
            {
                Id = "a1b2c3d4-e5f6-7890-1234-567890abcdef", Name = "User", NormalizedName = "USER"
            },
            new IdentityRole("Admin")
            {
                Id = "b2c3d4e5-f6a7-8901-2345-67890abcdef1", Name = "Admin", NormalizedName = "ADMIN"
            },
            new IdentityRole("Manager")
            {
                Id = "c3d4e5f6-a7b8-9012-3456-7890abcdef12", Name = "Manager", NormalizedName = "MANAGER"
            });
    }
}