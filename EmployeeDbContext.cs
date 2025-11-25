using EmployeeRegistrationSystem;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

public class EmployeeDbContext : DbContext
{
    public DbSet<Employee> Employees { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // LocalDB connection
        optionsBuilder.UseSqlServer("Server=Maryam-Bakhat;Database=EmployeeDB;Trusted_Connection=True;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Employee>().HasKey(e => e.EmpId);

        // Control EmpId yourself (no identity auto-increment)
        modelBuilder.Entity<Employee>()
            .Property(e => e.EmpId)
            .ValueGeneratedNever();

        // Optional constraints for cleaner schema
        modelBuilder.Entity<Employee>().Property(e => e.CNIC).HasMaxLength(13);
        modelBuilder.Entity<Employee>().Property(e => e.Name).HasMaxLength(100);
        modelBuilder.Entity<Employee>().Property(e => e.Department).HasMaxLength(50);
    }
}