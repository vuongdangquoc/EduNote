using Microsoft.EntityFrameworkCore;

namespace PRN231.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<AppUser> AppUsers { get; set; }
        public DbSet<FlashcardSet> FlashcardSets { get; set; }
        public DbSet<Flashcard> Flashcards { get; set; }
        public DbSet<Document> Documents { get; set; }
        public DbSet<Limit> Limits { get; set; }
        public DbSet<Report> Reports { get; set; }
        public DbSet<RevenueShare> RevenueShares { get; set; }
        public DbSet<Premium> Premiums { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<ModeratorLog> ModeratorLogs { get; set; }
        public DbSet<Rating> Rating { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<Test> Tests { get; set; }
        public DbSet<Reading> Readings { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<WithdrawalHistory> WithdrawalHistories { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<DepositHistory> DepositHistories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Rating>()
                .HasKey(r => new { r.UserID, r.DocumentID });

            modelBuilder.Entity<Comment>()
                .HasOne(c => c.Document)
                .WithMany(d => d.Comments)
                .HasForeignKey(c => c.DocumentID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Rating>()
                .HasOne(r => r.Document)
                .WithMany(d => d.Ratings)
                .HasForeignKey(r => r.DocumentID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RefreshToken>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Token).HasMaxLength(200).IsRequired();
                e.HasIndex(x => x.Token).IsUnique();
                e.HasOne(x => x.User)
                 .WithMany(u => u.RefreshTokens)
                 .HasForeignKey(x => x.UserId)
                 .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
