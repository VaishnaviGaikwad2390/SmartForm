using SmartForm.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace SmartForm.Infrastructure.Data;

public class SmartFormDbContext : DbContext
{
    public SmartFormDbContext(DbContextOptions<SmartFormDbContext> options) : base(options)
    {
    }

    public DbSet<DynamicForm> FormDefinitions => Set<DynamicForm>();
    public DbSet<FormElement> FormFields => Set<FormElement>();
    public DbSet<FieldOption> FieldOptions => Set<FieldOption>();
    public DbSet<SubmissionRecord> FormSubmissions => Set<SubmissionRecord>();
    public DbSet<AppUser> Users => Set<AppUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DynamicForm>(e =>
        {
            e.HasIndex(x => new { x.Name, x.Version }).IsUnique();
            e.Property(x => x.Name).HasMaxLength(100).IsRequired();
            e.Property(x => x.DisplayTitle).HasMaxLength(200);
        });

        modelBuilder.Entity<FormElement>(e =>
        {
            e.HasIndex(x => new { x.FormDefinitionId, x.FieldKey }).IsUnique();
            e.Property(x => x.FieldKey).HasMaxLength(100).IsRequired();
            e.Property(x => x.Label).HasMaxLength(200).IsRequired();
            e.HasOne(x => x.FormDefinition).WithMany(f => f.Fields).HasForeignKey(x => x.FormDefinitionId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<FieldOption>(e =>
        {
            e.Property(x => x.Value).HasMaxLength(200).IsRequired();
            e.Property(x => x.Label).HasMaxLength(200).IsRequired();
            e.HasOne(x => x.FormField).WithMany(f => f.Options).HasForeignKey(x => x.FormFieldId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<SubmissionRecord>(e =>
        {
            e.HasOne(x => x.FormDefinition).WithMany(f => f.Submissions).HasForeignKey(x => x.FormDefinitionId);
        });

        modelBuilder.Entity<AppUser>(e =>
        {
            e.HasIndex(x => x.Username).IsUnique();
            e.Property(x => x.Username).HasMaxLength(100).IsRequired();
            e.Property(x => x.Email).HasMaxLength(256);
        });

        InitialDataSeeder.Apply(modelBuilder);
    }
}
