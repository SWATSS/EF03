using EF03.Models;
using EF03.Configuration_Classes;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace EF03.Contexts
{
    internal class ITIDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=ITIEF03;Trusted_Connection=True;TrustServerCertificate=True");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.ApplyConfiguration(new StudentConfiguration());
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            #region Department
            modelBuilder.Entity<Department>()
                           .ToTable("Departments");
            modelBuilder.Entity<Department>()
                        .HasKey(D => D.Id);
            modelBuilder.Entity<Department>()
                        .Property(D => D.Name)
                        .IsRequired()
                        .HasColumnName("DeptName")
                        .HasColumnType("varchar(50)")
                        .HasDefaultValue("Software Eengineering");
            modelBuilder.Entity<Department>()
                        .Property(D => D.Hiring_Date)
                        .HasComputedColumnSql("GetDate()")
                        .IsRequired();
            modelBuilder.Entity<Department>()
                        .HasOne(d => d.Manager)
                        .WithOne(i => i.ManagedDepartment)
                        .HasForeignKey<Department>(d => d.Ins_ID)
                        .IsRequired();

            modelBuilder.Entity<Department>()
                        .HasMany(d => d.Instructors)
                        .WithOne(i => i.Department)
                        .HasForeignKey(i => i.Dept_ID)
                        .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Department>()
                        .HasMany(d => d.Students)
                        .WithOne(s => s.Department)
                        .HasForeignKey(s => s.Dep_Id)
                        .OnDelete(DeleteBehavior.Cascade);
            #endregion
            #region Topic
            modelBuilder.Entity<Topic>()
            .HasMany(t => t.Courses)
            .WithOne(c => c.Topic)
            .HasForeignKey(c => c.TopicId)
            .OnDelete(DeleteBehavior.Cascade);
            #endregion
        }


        public DbSet<Student> Students { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Topic> Topics { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Stud_Course> Stud_Courses { get; set; }
        public DbSet<Course_Inst> Course_Insts { get; set; }
    }
}
