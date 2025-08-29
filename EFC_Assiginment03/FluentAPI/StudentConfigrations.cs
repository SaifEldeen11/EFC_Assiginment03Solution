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
    internal class StudentConfigrations : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(S => S.Id)
                .IsRequired()
                .HasColumnName("StudentId")
                .HasColumnType("int");

            builder.Property(S => S.FName)
                .IsRequired()
                .HasColumnName("Student_First_Name")
                .HasColumnType("varchar")
                .HasMaxLength(50);

            builder.Property(S => S.LName)
                .HasColumnName("Student_Last_Name")
                .HasColumnType("varchar")
                .HasMaxLength(50)
                .IsRequired(false);

            builder.Property(S => S.Address)
                .HasColumnName("Student_Address")
                .HasColumnType("varchar")
                .HasMaxLength(100);

            builder.Property(S => S.St_Age)
                .IsRequired()
                .HasColumnName("Student_Age")
                .HasColumnType("int");
        }
    }
}
