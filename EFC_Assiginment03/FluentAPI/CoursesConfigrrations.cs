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
    internal class CoursesConfigrrations : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Id)
                .IsRequired()
                .HasColumnName("Course_Id")
                .HasColumnType("int")
                .ValueGeneratedOnAdd();

            builder.Property(c => c.Duration)
                .IsRequired()
                .HasColumnName("Course_Duration")
                .HasColumnType("int");

            builder.Property(c => c.Name)
                .IsRequired()
                .HasColumnName("Course_Name")
                .HasColumnType("int");

            builder.Property(c => c.Description)
                .HasColumnName("Course's Description")
                .HasColumnType("varchar")
                .HasMaxLength(250)
                .IsRequired(false);
        }
    }
}
