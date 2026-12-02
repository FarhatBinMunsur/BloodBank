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
        }
    }
}
