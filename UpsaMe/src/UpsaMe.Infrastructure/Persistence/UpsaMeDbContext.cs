using Microsoft.EntityFrameworkCore;
using UpsaMe.UpsaMe.Domain.Entities;
using Email = UpsaMe.UpsaMe.Domain.ValueObjects.Email;

namespace UpsaMe.UpsaMe.Infrastructure.Persistence;

public class UpsaMeDbContext : DbContext
{
    public UpsaMeDbContext(DbContextOptions<UpsaMeDbContext> options) : base(options) { }

    // === DbSets ===
    public DbSet<User> Users => Set<User>();
    public DbSet<Block> Blocks => Set<Block>();
    public DbSet<Career> Careers => Set<Career>();
    public DbSet<Skill> SubjectSkills => Set<Skill>();
    public DbSet<Post> Posts => Set<Post>();
    public DbSet<ContactRequest> ContactRequests => Set<ContactRequest>();
    public DbSet<ChatThread> ChatThreads => Set<ChatThread>();
    public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();
    public DbSet<Rating> Ratings => Set<Rating>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<Report> Reports => Set<Report>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ===== ValueObject Email como owned type =====
        modelBuilder.Entity<User>().OwnsOne<Email>(u => u.InstitutionalEmail, eb =>
        {
            eb.Property(e => e.Value)
              .HasColumnName("InstitutionalEmail")
              .IsRequired();

            eb.Property(e => e.Year)
              .HasColumnName("InstitutionalEmailYear");

            eb.Property(e => e.Serial)
              .HasColumnName("InstitutionalEmailSerial");

            eb.HasIndex(e => e.Value).IsUnique();
        });

        // ===== Filtros lógicos =====
        modelBuilder.Entity<User>().HasQueryFilter(u => u.DeletedAt == null);
        modelBuilder.Entity<Post>().HasQueryFilter(p => p.DeletedAt == null);

        // ===== Índices útiles =====
        modelBuilder.Entity<Skill>()
            .HasIndex(x => new { x.UserId, x.SubjectName })
            .IsUnique();

        modelBuilder.Entity<ContactRequest>()
            .HasIndex(x => new { x.PostId, x.HelperId })
            .IsUnique();

        modelBuilder.Entity<Post>()
            .HasIndex(x => new { x.State, x.CreatedAt });

        modelBuilder.Entity<Post>()
            .HasIndex(x => new { x.CareerId, x.State, x.CreatedAt });

        modelBuilder.Entity<ChatMessage>()
            .HasIndex(x => new { x.ThreadId, x.SentAt });

        modelBuilder.Entity<Career>()
            .HasIndex(c => c.Slug)
            .IsUnique();

        // (Opcional) Evitar ratings duplicados exactos por autor→target→post
        // modelBuilder.Entity<Rating>()
        //     .HasIndex(r => new { r.AuthorId, r.TargetUserId, r.PostId })
        //     .IsUnique(false);

        // ===== Relaciones Block (coinciden con tu entidad Block.cs) =====
        modelBuilder.Entity<Block>(b =>
        {
            b.HasKey(x => x.Id);

            b.HasOne(x => x.Blocker)
             .WithMany(u => u.BlocksInitiated)
             .HasForeignKey(x => x.BlockerId)
             .OnDelete(DeleteBehavior.Restrict);

            b.HasOne(x => x.BlockedUser)
             .WithMany(u => u.BlocksReceived)
             .HasForeignKey(x => x.BlockedUserId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        base.OnModelCreating(modelBuilder);
    }
}
