using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OfficeQueue.Models;




namespace OfficeQueue.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options)  
        : IdentityDbContext <ApplicationUser,IdentityRole<int>,int>(options)
    {
        public DbSet<College> Colleges => Set<College>();
        public DbSet<Faculty> Faculties => Set<Faculty>();
        public DbSet<Department> Departments => Set<Department>();
        public DbSet<Programme> Programmes => Set<Programme>();
        public DbSet<ProgrammeStream> ProgrammeStreams => Set<ProgrammeStream>();
        public DbSet<Student> Students => Set<Student>();

        public DbSet<Lecturer> Lecturers => Set<Lecturer>();
        public DbSet<Admin> Admins => Set<Admin>();
        public DbSet<OfficeHours> OfficeHours => Set<OfficeHours>();
        public DbSet<Session> Sessions => Set<Session>();
        public DbSet<Visit> Visits => Set<Visit>();


        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<College>().HasIndex(c => c.Name).IsUnique();

            builder.Entity<Faculty>().HasIndex(f => new { f.CollegeId, f.Name }).IsUnique();

            builder.Entity<Department>().HasIndex(d => new { d.FacultyId, d.Name }).IsUnique();

            builder.Entity<ProgrammeStream>().HasIndex(s => new { s.ProgrammeId,s.DepartmentId, s.Name }).IsUnique();

            builder.Entity<Student>().HasIndex(s => s.StudentNumber).IsUnique();

            builder.Entity<Lecturer>().HasIndex(l => l.StaffNumber).IsUnique();

            builder.Entity<Session>().HasIndex(s => new { s.LecturerId, s.Date, s.StartTime }).IsUnique();




            builder.Entity<Student>().HasOne(s => s.User).WithOne().HasForeignKey<Student>(s => s.UserId);
            builder.Entity<Lecturer>().HasOne(l => l.User).WithOne().HasForeignKey<Lecturer>(l => l.UserId);
            builder.Entity<Admin>().HasOne(a => a.User).WithOne().HasForeignKey<Admin>(a => a.UserId);



            builder.Entity<OfficeHours>().Property(h => h.DayOfWeek).HasConversion<string>().HasMaxLength(10);
            builder.Entity<Session>().Property(s => s.Status).HasConversion<string>().HasMaxLength(20);
            builder.Entity<Visit>().Property(v => v.Kind).HasConversion<string>().HasMaxLength(20);
            builder.Entity<Visit>().Property(v => v.Status).HasConversion<string>().HasMaxLength(20);



            builder.Entity<Admin>().ToTable(t => t.HasCheckConstraint(
            "CK_Admin_OneArea", "[CollegeId] IS NULL OR [FacultyId] IS NULL"));
            builder.Entity<OfficeHours>().ToTable(t => t.HasCheckConstraint(
                "CK_OfficeHours_Times", "[EndTime] > [StartTime]"));
            builder.Entity<Session>().ToTable(t => t.HasCheckConstraint(
                "CK_Session_Times", "[EndTime] > [StartTime]"));


           
            builder.Entity<Visit>()
                .HasIndex(v => new { v.SessionId, v.SlotStart }, "IX_Visit_OnePerSlot")
                .IsUnique()
                .HasFilter("[SlotStart] IS NOT NULL AND [Status] <> N'Cancelled'");

            
            builder.Entity<Visit>()
                .HasIndex(v => new { v.SessionId, v.StudentId }, "IX_Visit_OneActivePerStudent")
                .IsUnique()
                .HasFilter("[Status] IN (N'Booked', N'Waiting', N'Called')");




            foreach (var type in builder.Model.GetEntityTypes()
                     .Where(t => t.ClrType.Namespace == typeof(Visit).Namespace))
            {
                type.SetTableName(type.ClrType.Name);

                foreach (var key in type.GetForeignKeys())
                    key.DeleteBehavior = DeleteBehavior.Restrict;
            }

            builder.Entity<ApplicationUser>().ToTable("User");
        }
    }






}



