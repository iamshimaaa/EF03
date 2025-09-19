using EF03Demo.Configuration;
using EF03Demo.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace EF03Demo.Context
{
    public class DBContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("server=.; database=EF03Demo; trusted_connection=True; TrustServerCertificate=True")
                .UseLazyLoadingProxies();
        }

        public DbSet<Course> courses { get; set; }
        public DbSet<Student> students { get; set; }
        public DbSet<StudentCourse> studentcourses { get; set; }
        public DbSet<Department> departments { get; set; }
        public DbSet<Employee> Employees { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.Entity<Course>()
            //    .HasMany(x => x.Student)
            //    .WithMany(x => x.course);

            modelBuilder.Entity<StudentCourse>()
                .HasKey(x => new { x.StudentID, x.courseID });

            base.OnModelCreating(modelBuilder);

            //modelBuilder.ApplyConfiguration(new DepartmentConfiguration());
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
