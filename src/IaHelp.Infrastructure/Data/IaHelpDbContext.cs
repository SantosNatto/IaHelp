using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using IaHelp.Core.Entities;

namespace IaHelp.Infrastructure.Data
{
    public class IaHelpDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
    {
        public IaHelpDbContext(DbContextOptions<IaHelpDbContext> options) : base(options) { }

        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<ConsentRecord> ConsentRecords { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Ticket>(b =>
            {
                b.ToTable("tickets");
                b.HasKey(t => t.Id);
                b.Property(t => t.Title).HasMaxLength(250).IsRequired();
            });

            builder.Entity<ConsentRecord>(b =>
            {
                b.ToTable("consents");
                b.HasKey(c => c.Id);
            });
        }
    }
}
