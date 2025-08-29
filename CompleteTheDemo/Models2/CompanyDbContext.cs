using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace EFC_Assiginment03.Models2
{
    internal class CompanyDbContext : DbContext
    {
        //public CompanyDbContext() : base()
        //{ 
        //}

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Server = .; Database = Sefo'sCompany; Trusted_Connection = True; TrustServerCertificate = True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //base.OnModelCreating(modelBuilder);

            //modelBuilder.ApplyConfiguration(new EmployeeConfigurations());
            //modelBuilder.ApplyConfiguration(new DepartmentConfigurations());

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            //modelBuilder.Entity<Department>()
            //            .ToTable("Departments", "dbo");

            //modelBuilder.Entity<Department>()
            //            //.HasKey(D => new {D.DeptId, D.Code});
            //            .HasKey(D => D.DeptId);

            //modelBuilder.Entity<Department>()
            //            .Property<string>(D => D.DepartmentName)
            //            .HasColumnType("varchar")
            //            .HasMaxLength(50)
            //            .HasColumnName("Name")
            //            .IsRequired();

            //modelBuilder.Entity<Department>()
            //            .Property(D => D.DateOfCreation)
            //            //.HasDefaultValue(DateTime.Now);
            //            .HasComputedColumnSql("GetDate()");

            //modelBuilder.Entity<Department>(builder =>
            //{
            //    builder.ToTable("Departments", "dbo");

            //    builder.HasKey(D => D.DeptId);

            //    builder.Property<string>(D => D.DepartmentName)
            //            .HasColumnType("varchar")
            //            .HasMaxLength(50)
            //            .HasColumnName("Name")
            //            .IsRequired();

            //    builder.Property(D => D.DateOfCreation)
            //            //.HasDefaultValue(DateTime.Now);
            //            .HasComputedColumnSql("GetDate()");
            //});


            //modelBuilder.Entity<Employee>()
            //            .Property(E => E.Salary)
            //            .HasDefaultValue(4000);

            //modelBuilder.Entity<Employee>()
            //            .Property(E => E.EmpId)
            //            .UseIdentityColumn(1, 2);

            //modelBuilder.Entity<Employee>(builder =>
            //{
            //    builder.Property(E => E.Salary)
            //            .HasDefaultValue(4000);

            //    builder.Property(E => E.EmpId)
            //            .UseIdentityColumn(1, 2);
            //});

            modelBuilder.Entity<Department>().HasData(
                new Department()
                {
                    Code = 101,
                    DateOfCreation = new DateOnly(2025, 6, 1),
                    DepartmentName = "HR"
                }
                ,
                new Department()
                {
                    Code = 102,
                    DateOfCreation = new DateOnly(2025, 6, 2),
                    DepartmentName = "Sales"
                },
                new Department()
                {
                    Code = 103,
                    DateOfCreation = new DateOnly(2025, 6, 3),
                    DepartmentName = "SoftWare"
                }
                );
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Project> Projects { get; set; }
    }
}
