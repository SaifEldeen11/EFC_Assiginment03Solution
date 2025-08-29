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
    internal class Stud_Courses_Configrations : IEntityTypeConfiguration<Stud_Courses>
    {
        public void Configure(EntityTypeBuilder<Stud_Courses> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(s => s.Id)
                .IsRequired()
                .HasColumnName("Id");

            builder.Property(s => s.Garde)
                .IsRequired()
                .HasColumnName("Student's_Grade");
        }
    }
}
