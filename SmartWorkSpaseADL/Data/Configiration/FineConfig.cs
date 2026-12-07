
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartWorkSpaseADL.Entities;

namespace SmartWorkSpaseADL.Data.Configiration
{
    public class FineConfig : IEntityTypeConfiguration<Fine>
    {
        public void Configure(EntityTypeBuilder<Fine> builder)
        {
            builder.HasKey(f => f.Id);

            builder.Property(f => f.Amount)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.HasOne(f => f.ApplicationUser)
                .WithMany(e => e.Fines)
                .HasForeignKey(f => f.ApplicationUserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(f => f.Payroll)
                .WithMany(p => p.Fines)
                .HasForeignKey(f => f.PayrollId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
