using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using demo3.Models;

namespace demo3.Models
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Drug> Drugs { get; set; }
        public DbSet<Disease> Diseases { get; set; }
        public DbSet<DrugInteraction> DrugInteractions { get; set; }
        public DbSet<DrugDiseaseInteraction> DrugDiseaseInteractions { get; set; }
        public DbSet<Prescription> Prescriptions { get; set; }
        public DbSet<PrescriptionDetail> PrescriptionDetails { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<UserDisease> UserDiseases { get; set; }
        public DbSet<VitalSign> VitalSigns { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<UserDisease>()
                .HasKey(ud => new { ud.UserId, ud.DiseaseId });

            modelBuilder.Entity<UserDisease>()
                .HasOne(ud => ud.User)
                .WithMany(u => u.UserDiseases)
                .HasForeignKey(ud => ud.UserId);

            modelBuilder.Entity<UserDisease>()
                .HasOne(ud => ud.Disease)
                .WithMany()
                .HasForeignKey(ud => ud.DiseaseId);

            modelBuilder.Entity<VitalSign>()
                .HasOne(v => v.User)
                .WithMany()
                .HasForeignKey(v => v.UserId);
        }
    }
}