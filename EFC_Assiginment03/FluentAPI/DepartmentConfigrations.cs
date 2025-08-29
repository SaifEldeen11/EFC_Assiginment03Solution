using EFC_Assiginment03.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFC_Assiginment03.FluentAPI
{
    internal class DepartmentConfigrations : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(d => d.Id)
                .IsRequired()
                .HasColumnName("DepartmentId")
                .HasColumnType("int");

            builder.Property(d => d.Name)
                .IsRequired()
                .HasColumnName("Department_Name")
                .HasColumnType("varchar")
                .HasMaxLength(100);

            builder.Property(d => d.HiringDate)
                .IsRequired()
                .HasColumnName("Department_Hiring_Date")
                .HasColumnType("varchar")
                .HasMaxLength(20);
        }
    }
}
