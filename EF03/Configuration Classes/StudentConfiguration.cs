using EF03.Models;
using EF03.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF03.Configuration_Classes
{
    internal class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.ToTable("Student");
            builder.Property(S => S.Age)
                   .IsRequired();
            builder.Property(S => S.FName)
                   .HasColumnName("FirstName")
                   .HasColumnType("varchar(50)")
                   .IsRequired();
            builder.Property(S => S.LName)
                   .HasColumnName("LastName")
                   .HasColumnType("varchar(50)");
            builder.HasOne(E => E.Department)
                   .WithMany(D => D.Students)
                   .HasForeignKey(E => E.Dep_Id);
        }
    }
}
