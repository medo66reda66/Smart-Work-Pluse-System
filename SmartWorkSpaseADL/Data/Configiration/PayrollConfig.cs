
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartWorkSpaseADL.Entities;

namespace SmartWorkSpaseADL.Data.Configiration
{
    public class PayrollConfig : IEntityTypeConfiguration<Payroll>
    {
        public void Configure(EntityTypeBuilder<Payroll> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.ApplicationuserId)
                .IsRequired();

            builder.Property(p => p.Year)
                .IsRequired();

            builder.Property(p => p.Month)
                .IsRequired();

            builder.Property(p => p.BaseSalary)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(p => p.OvertimeTotal)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(p => p.RewardsTotal)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(p => p.GrossSalary)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(p => p.FinesTotal)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(p => p.AttendanceDeductions)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(p => p.TotalDeductions)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(p => p.NetSalary)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(p => p.Status)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(p => p.CreatedAt)
                .IsRequired();

            // One payroll per employee per month.
            builder.HasIndex(p => new
            {
                p.ApplicationuserId,
                p.Year,
                p.Month
            })
            .IsUnique();

            builder.HasOne(p => p.Applicationuser)
                .WithMany(e => e.Payrolls)
                .HasForeignKey(p => p.ApplicationuserId)
                .OnDelete(DeleteBehavior.Restrict);

            // The user who approved this payroll.
            builder.HasOne(p => p.ApprovedBy)
                .WithMany()
                .HasForeignKey(p => p.ApprovedById)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
