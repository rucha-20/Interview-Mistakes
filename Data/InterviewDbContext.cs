using InterviewMistakes.Models;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<interview_mistake> interview_mistakes { get; set; }
    public DbSet<mistake_type> mistake_types { get; set; }
    public DbSet<difficulty_level> difficulty_levels { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<interview_mistake>()
            .HasOne(q => q.mistake_type)
            .WithMany(m => m.interview_mistakes)
            .HasForeignKey(q => q.fk_mistake_type_id)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<interview_mistake>()
            .HasOne(q => q.difficulty_level)
            .WithMany(d => d.interview_mistakes)
            .HasForeignKey(q => q.fk_difficulty_level_id)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
