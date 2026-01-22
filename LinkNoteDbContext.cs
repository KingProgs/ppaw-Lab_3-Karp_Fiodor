using System.Data.Entity;
using Repository_DBFirst.Models;

namespace Repository_DBFirst
{
    public class LinkNoteDbContext : DbContext
    {
        public LinkNoteDbContext() : base("name=LinkNoteConnection") { }

        public DbSet<User> Users { get; set; }
        public DbSet<Note> Notes { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().ToTable("users");
            modelBuilder.Entity<Note>().ToTable("notes");

            modelBuilder.Entity<User>().HasKey(u => u.id);
            modelBuilder.Entity<Note>().HasKey(n => n.id);

            modelBuilder.Entity<User>()
                .HasMany(u => u.Notes)
                .WithRequired(n => n.User)
                .HasForeignKey(n => n.user_id);

            base.OnModelCreating(modelBuilder);
        }
    }
}
