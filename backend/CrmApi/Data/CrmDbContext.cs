using Microsoft.EntityFrameworkCore;
using CrmApi.Models;

namespace CrmApi.Data;

public class CrmDbContext : DbContext
{
    public CrmDbContext(DbContextOptions<CrmDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Team> Teams => Set<Team>();
    public DbSet<Person> Persons => Set<Person>();
    public DbSet<PersonTag> PersonTags => Set<PersonTag>();
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<JobRequest> JobRequests => Set<JobRequest>();
    public DbSet<JobRequestCandidate> JobRequestCandidates => Set<JobRequestCandidate>();
    public DbSet<Communication> Communications => Set<Communication>();
    public DbSet<CommunicationAttachment> CommunicationAttachments => Set<CommunicationAttachment>();
    public DbSet<Document> Documents => Set<Document>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.PasswordHash).IsRequired();
            
            entity.HasOne(e => e.Team)
                .WithMany(t => t.Members)
                .HasForeignKey(e => e.TeamId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Team>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
        });

        modelBuilder.Entity<Person>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Email);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
            
            entity.HasOne(e => e.Company)
                .WithMany(c => c.Contacts)
                .HasForeignKey(e => e.CompanyId)
                .OnDelete(DeleteBehavior.SetNull);
                
            entity.HasOne(e => e.ResponsibleUser)
                .WithMany(u => u.AssignedPersons)
                .HasForeignKey(e => e.ResponsibleUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<PersonTag>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.PersonId, e.Tag }).IsUnique();
            entity.Property(e => e.Tag).IsRequired().HasMaxLength(50);
            
            entity.HasOne(e => e.Person)
                .WithMany(p => p.Tags)
                .HasForeignKey(e => e.PersonId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Company>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Name);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
            
            entity.HasOne(e => e.ResponsibleUser)
                .WithMany(u => u.AssignedCompanies)
                .HasForeignKey(e => e.ResponsibleUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<JobRequest>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(255);
            
            entity.HasOne(e => e.Company)
                .WithMany(c => c.JobRequests)
                .HasForeignKey(e => e.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);
                
            entity.HasOne(e => e.ResponsibleUser)
                .WithMany()
                .HasForeignKey(e => e.ResponsibleUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<JobRequestCandidate>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.JobRequestId, e.PersonId }).IsUnique();
            
            entity.HasOne(e => e.JobRequest)
                .WithMany(j => j.Candidates)
                .HasForeignKey(e => e.JobRequestId)
                .OnDelete(DeleteBehavior.Cascade);
                
            entity.HasOne(e => e.Person)
                .WithMany(p => p.JobRequestCandidates)
                .HasForeignKey(e => e.PersonId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Communication>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.OutlookMessageId);
            entity.Property(e => e.Subject).IsRequired().HasMaxLength(500);
            
            entity.HasOne(e => e.Person)
                .WithMany(p => p.Communications)
                .HasForeignKey(e => e.PersonId)
                .OnDelete(DeleteBehavior.SetNull);
                
            entity.HasOne(e => e.Company)
                .WithMany(c => c.Communications)
                .HasForeignKey(e => e.CompanyId)
                .OnDelete(DeleteBehavior.SetNull);
                
            entity.HasOne(e => e.JobRequest)
                .WithMany(j => j.Communications)
                .HasForeignKey(e => e.JobRequestId)
                .OnDelete(DeleteBehavior.SetNull);
                
            entity.HasOne(e => e.CreatedByUser)
                .WithMany(u => u.Communications)
                .HasForeignKey(e => e.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<CommunicationAttachment>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FileName).IsRequired().HasMaxLength(255);
            
            entity.HasOne(e => e.Communication)
                .WithMany(c => c.Attachments)
                .HasForeignKey(e => e.CommunicationId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Document>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
            entity.Property(e => e.SharePointUrl).IsRequired();
            
            entity.HasOne(e => e.Company)
                .WithMany(c => c.Documents)
                .HasForeignKey(e => e.CompanyId)
                .OnDelete(DeleteBehavior.SetNull);
                
            entity.HasOne(e => e.Person)
                .WithMany()
                .HasForeignKey(e => e.PersonId)
                .OnDelete(DeleteBehavior.SetNull);
                
            entity.HasOne(e => e.CreatedByUser)
                .WithMany()
                .HasForeignKey(e => e.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.CreatedAt);
            entity.HasIndex(e => new { e.EntityType, e.EntityId });
            entity.Property(e => e.EntityType).IsRequired().HasMaxLength(100);
            
            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }
}
