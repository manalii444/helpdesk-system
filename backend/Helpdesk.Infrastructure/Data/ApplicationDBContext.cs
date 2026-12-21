using Helpdesk.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Helpdesk.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Role> Roles { get; set; }

    public DbSet<User> Users { get; set; }

    public DbSet<Ticket> Tickets { get; set; }

    public DbSet<Category> Categories { get; set; }

    public DbSet<TicketComment> TicketComments { get; set; }

    public DbSet<TicketAttachment> TicketAttachments { get; set; }

    public DbSet<TicketHistory> TicketHistories { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(r => r.Id);

            entity.Property(r => r.Name)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasIndex(r => r.Name)
                .IsUnique();
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);

            entity.Property(u => u.FullName)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(u => u.Email)
                .IsRequired()
                .HasMaxLength(150);

            entity.HasIndex(u => u.Email)
                .IsUnique();

            entity.Property(u => u.PasswordHash)
                .IsRequired();

            entity.HasOne(u => u.Role)
                .WithMany()
                .HasForeignKey(u => u.RoleId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(c => c.Description)
                .HasMaxLength(500);

            entity.HasIndex(c => c.Name)
                .IsUnique();

            entity.HasData(
                new Category
                {
                    Id = 1,
                    Name = "Technical Support",
                    Description = "Software, hardware and technical issues"
                },
                new Category
                {
                    Id = 2,
                    Name = "Account & Access",
                    Description = "Login, registration and account-related issues"
                },
                new Category
                {
                    Id = 3,
                    Name = "Billing",
                    Description = "Payment, invoice and billing-related issues"
                },
                new Category
                {
                    Id = 4,
                    Name = "General Inquiry",
                    Description = "General questions and other support requests"
                }
            );
        });

        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.Property(t => t.TicketNumber)
                .IsRequired()
                .HasMaxLength(30);

            entity.HasIndex(t => t.TicketNumber)
                .IsUnique();

            entity.Property(t => t.Title)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(t => t.Description)
                .IsRequired();

            entity.Property(t => t.Priority)
                .HasConversion<string>()
                .HasMaxLength(20);

            entity.Property(t => t.Status)
                .HasConversion<string>()
                .HasMaxLength(20);
        });

        modelBuilder.Entity<Ticket>()
            .HasOne(t => t.Category)
            .WithMany(c => c.Tickets)
            .HasForeignKey(t => t.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Ticket>()
            .HasOne(t => t.CreatedBy)
            .WithMany()
            .HasForeignKey(t => t.CreatedById)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Ticket>()
            .HasOne(t => t.AssignedTo)
            .WithMany()
            .HasForeignKey(t => t.AssignedToId)
            .OnDelete(DeleteBehavior.Restrict);


        modelBuilder.Entity<TicketComment>(entity =>
        {
            entity.HasKey(tc => tc.Id);

            entity.Property(tc => tc.Content)
                .IsRequired()
                .HasMaxLength(2000);

            entity.Property(tc => tc.CreatedAt)
                .IsRequired();

            entity.HasOne(tc => tc.Ticket)
                .WithMany(t => t.Comments)
                .HasForeignKey(tc => tc.TicketId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(tc => tc.User)
                .WithMany(u => u.TicketComments)
                .HasForeignKey(tc => tc.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<TicketAttachment>(entity =>
        {
            entity.HasKey(ta => ta.Id);

            entity.Property(ta => ta.FileName)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(ta => ta.StoredFileName)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(ta => ta.FilePath)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(ta => ta.ContentType)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(ta => ta.FileSize)
                .IsRequired();

            entity.Property(ta => ta.UploadedAt)
                .IsRequired();

            entity.HasOne(ta => ta.Ticket)
                .WithMany(t => t.Attachments)
                .HasForeignKey(ta => ta.TicketId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(ta => ta.UploadedBy)
                .WithMany()
                .HasForeignKey(ta => ta.UploadedById)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<TicketHistory>(entity =>
        {
            entity.HasKey(th => th.Id);

            entity.Property(th => th.Action)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(th => th.OldValue)
                .HasMaxLength(1000);

            entity.Property(th => th.NewValue)
                .HasMaxLength(1000);

            entity.Property(th => th.ChangedAt)
                .IsRequired();

            entity.HasOne(th => th.Ticket)
                .WithMany(t => t.Histories)
                .HasForeignKey(th => th.TicketId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(th => th.ChangedBy)
                .WithMany(u => u.TicketHistories)
                .HasForeignKey(th => th.ChangedById)
                .OnDelete(DeleteBehavior.Restrict);
        });


    }

}