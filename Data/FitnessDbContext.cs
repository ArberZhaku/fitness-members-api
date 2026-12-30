using System;
using FitnessMembersAPI.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FitnessMembersAPI.Data
{
    public class FitnessDbContext : IdentityDbContext<IdentityUser>
    {
        public FitnessDbContext(DbContextOptions<FitnessDbContext> options)
            : base(options)
        {
        }

        public DbSet<Member> Members { get; set; }
        public DbSet<FitnessClass> FitnessClasses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Member>()
                .HasIndex(m => m.Email)
                .IsUnique();

            modelBuilder.Entity<FitnessClass>().HasData(
                new FitnessClass
                {
                    Id = 1,
                    Name = "Strength Training",
                    Instructor = "John Smith",
                    Schedule = new DateTime(2027, 1, 5, 10, 0, 0, DateTimeKind.Utc)
                },
                new FitnessClass
                {
                    Id = 2,
                    Name = "Yoga",
                    Instructor = "Sarah Johnson",
                    Schedule = new DateTime(2027, 1, 5, 12, 0, 0, DateTimeKind.Utc)
                },
                new FitnessClass
                {
                    Id = 3,
                    Name = "Cardio",
                    Instructor = "Michael Brown",
                    Schedule = new DateTime(2027, 1, 5, 14, 0, 0, DateTimeKind.Utc)
                }
            );
        }
    }
}