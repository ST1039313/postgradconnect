using AuthDemo.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PostgradConnect.Models;

namespace AuthDemo.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser, IdentityRole, string>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<ServiceRequest> ServiceRequests { get; set; }
        public DbSet<Consultant> Consultants { get; set; }

        public DbSet<feedback> Feedbacks { get; set; }


        public DbSet<Resource> Resources { get; set; }

        public DbSet<Rating> Rating { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed sample consultants
            modelBuilder.Entity<Consultant>().HasData(
                new Consultant { Id = 1, FullName = "John Doe", Department = "IT Services" },
                new Consultant { Id = 2, FullName = "Jane Smith", Department = "Student Affairs" }
              

            );
        }
    }
}

