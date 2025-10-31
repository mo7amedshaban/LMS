using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using my_api.Models;

namespace my_api.Data
{
    public class AppDbContext: IdentityDbContext<AppUser>
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<AppUser>().ToTable("Users","Security");
            
            builder.Entity<IdentityRole>().ToTable("Roles", "Security");

            builder.Entity<IdentityUserRole<string>>().ToTable("UserRoles", "Security");

            builder.Entity<IdentityUserClaim<string>>().ToTable("UserClaims", "Security");
            
            builder.Entity<IdentityUserLogin<string>>().ToTable("UserLogins", "Security");
            
            builder.Entity<IdentityRoleClaim<string>>().ToTable("RoleClaims", "Security");

            builder.Entity<IdentityUserToken<string>>().ToTable("UserTokens", "Security");
            
            
            // seed function
            SeedData(builder);
        }
        



    private void SeedData(ModelBuilder builder)
    {
       
        var students = new List<Student>()
        {
            new Student 
            { 
                StudentId = 1, 
                Name = "John Doe", 
                Age = 20, 
                Address = "123 Main St, Cairo", 
                Image = "student1.jpg", 
            },
            new Student 
            { 
                StudentId = 2, 
                Name = "Jane Smith", 
                Age = 21, 
                Address = "456 Side Rd, Giza", 
                Image = "student2.jpg", 
               
            }
        };
        var departments = new List<Department>()
        {
            new Department 
            { 
                DepartmentId = 1, 
                Name = "Software Engineering", 
                Manager = "Dr. Samer", 
                Location = "Building B", 
            },
            new Department 
            { 
                DepartmentId = 2, 
                Name = "Network Systems", 
                Manager = "Eng. Leila", 
                Location = "Building C", 
            }
        };
       
        
        //
        
        builder.Entity<Department>().HasData(departments);
        builder.Entity<Student>().HasData(students);
        
    }

        public DbSet<Student> Students { get; set; }
        public DbSet<Department> Departments { get; set; }


    }
}