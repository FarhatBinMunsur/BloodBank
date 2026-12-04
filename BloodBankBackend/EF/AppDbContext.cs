using Microsoft.EntityFrameworkCore;
using BloodBankBackend.Models;

namespace BloodBankBackend.EF
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext>opt):base(opt)
        {

        }

        public DbSet<User> Users {  get; set; }

        public DbSet<BloodRequest> BloodRequests { get; set; }

        public DbSet<Notification> Notifications { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<BloodRequest>()
            .HasOne(br => br.Receiver)
            .WithMany()
            .HasForeignKey(br => br.ReceiverId)
            .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<BloodRequest>()
            .HasOne(br => br.Donor)
            .WithMany()
            .HasForeignKey(br => br.DonorId)
            .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<Notification>()
            .HasOne(n => n.Sender)
            .WithMany()
            .HasForeignKey(n => n.SenderId)
            .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Notification>()
                .HasOne(n => n.Receiver)
                .WithMany()
                .HasForeignKey(n => n.ReceiverId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Notification>()
                .HasOne(n => n.BloodRequest)
                .WithMany()
                .HasForeignKey(n => n.BloodRequestId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
