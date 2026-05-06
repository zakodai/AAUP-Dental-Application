
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using AAUPDental.Models.Domain;
using System.CodeDom.Compiler;
using System.Reflection.Emit;

namespace AAUPDental.Models.Data
{
    public class DentalDBContext : IdentityDbContext
    {
        public DentalDBContext()
        {
        }

        public DentalDBContext(DbContextOptions<DentalDBContext> options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Admin> Admin { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Report> Reports { get; set; }
        public DbSet<PatientStudent> PatientStudents { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<PatientStudent>()
         .HasKey(ps => new { ps.PatientId, ps.StudentId });

            builder.Entity<PatientStudent>()
                .HasOne(ps => ps.Patient)
                .WithMany(p => p.PatientStudents)
                .HasForeignKey(ps => ps.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<PatientStudent>()
                .HasOne(ps => ps.Student)
                .WithMany(s => s.PatientStudents)
                .HasForeignKey(ps => ps.StudentId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.Entity<Student>()
                .HasOne(s => s.Instructor)
                .WithMany(i => i.Students)
                .HasForeignKey(s => s.InstructorId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.Entity<Report>()
                .HasOne(s => s.Student)
                .WithMany(i => i.Reports)
                .HasForeignKey(s => s.StudentId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.Entity<Appointment>()
                .HasOne(s => s.Student)
                .WithMany(i => i.Appointments)
                .HasForeignKey(s => s.StudentId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
