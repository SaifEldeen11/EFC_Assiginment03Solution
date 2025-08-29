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
    internal class InstructorConfigrations : IEntityTypeConfiguration<Instructor>
    {
        public void Configure(EntityTypeBuilder<Instructor> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(i => i.Id)
                .IsRequired()
                .HasColumnType("int")
                .HasColumnName("InstructorId");

            builder.Property(i => i.Name)
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnName("InstructorName");

            builder.Property(i => i.Adress)
                .HasMaxLength(200)
                .HasColumnName("InstructorAddress")
                .HasColumnType("varchar")
                .IsRequired(false);

            builder.Property(i => i.Bonus)
                .HasColumnName("InstructorBonus")
                .HasColumnType("int")
                .IsRequired(false);

            builder.Property(i => i.Salary)
                .IsRequired()
                .HasColumnName("InstructorSalary")
                .HasColumnType("int");

            builder.Property(i => i.HourRate)
                .IsRequired()
                .HasColumnName("InstructorHourRate")
                .HasColumnType("int");

        }
    }
}
