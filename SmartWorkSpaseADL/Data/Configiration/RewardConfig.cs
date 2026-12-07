
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartWorkSpaseADL.Entities;

namespace SmartWorkSpaseADL.Data.Configiration
{
    public class RewardConfig : IEntityTypeConfiguration<Reward>
    {
        public void Configure(EntityTypeBuilder<Reward> builder)
        {
            builder.HasKey(r => r.Id);

            builder.Property(r => r.Amount)
                .HasColumnType("decimal(18,2)");

            builder.HasOne(r => r.ApplicationUser)
                .WithMany(e => e.Rewards)
                .HasForeignKey(r => r.ApplicationUserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(r => r.Payroll)
                .WithMany(p => p.Rewards)
                .HasForeignKey(r => r.PayrollId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
