using JobPortalNew.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace JobPortalNew.DataAccess.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<ApplicationUser> ApplicationUsers { get; set; }
        public DbSet<CompanyJob> CompanyJobs { get; set; }
        public DbSet<JobResponsibility> JobResponsibilities { get; set; }
        public DbSet<JobQualification> JobQualifications { get; set; }
        public DbSet<JobCandidate> JobCandidates { get; set; }
        public DbSet<Bookmark> Bookmarks { get; set; }
        public DbSet<Contact> Contacts { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<JobCandidate>()
                .HasOne(jc => jc.CompanyJob)
                .WithMany()
                .HasForeignKey(jc => jc.CompanyJobId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<JobCandidate>()
                .HasOne(jc => jc.Candidate)
                .WithMany()
                .HasForeignKey(jc => jc.CandidateId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<JobCandidate>()
                .HasOne(jc => jc.CompanyJob)
                .WithMany(cj => cj.JobCandidates)
                .HasForeignKey(jc => jc.CompanyJobId)
                .OnDelete(DeleteBehavior.Restrict); // penting

            modelBuilder.Entity<Category>().HasData(
                new Category
                {
                    Id = 1,
                    Name = "Developer",
                    Icon = "fa fa-code",
                    SoftDeletes = 0,
                    CreatedAt = new DateTime(2026, 2, 19),
                    UpdatedAt = new DateTime(2026, 2, 19)

                },
                new Category
                {
                    Id = 2,
                    Name = "QA",
                    Icon = "fa fa-code",
                    SoftDeletes = 0,
                    CreatedAt = new DateTime(2026, 2, 19),
                    UpdatedAt = new DateTime(2026, 2, 19)
                }
             );
        }
    }
}