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
    internal class TopicConfigrations : IEntityTypeConfiguration<Topic>
    {
        public void Configure(EntityTypeBuilder<Topic> builder)
        {
            builder.HasKey(t => t.Id);
            builder.Property(T => T.Id)
                .IsRequired()
                .HasColumnName("TopicId")
                .HasColumnType("int");

            builder.Property(t => t.Name)
                .HasColumnName("Toic_Name")
                .HasColumnType("varchar");
        }
    }
}
