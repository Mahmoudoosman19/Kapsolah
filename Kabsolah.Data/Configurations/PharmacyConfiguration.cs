using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Kabsolah.Core.Entities;

namespace Kabsolah.Data.Configurations
{
    public class PharmacyConfiguration : IEntityTypeConfiguration<Pharmacy>
    {
        public void Configure(EntityTypeBuilder<Pharmacy> builder)
        {
            // 1. الجدول
            builder.ToTable("Pharmacies");

            // 2. الحقول
            builder.Property(p => p.Name)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(p => p.OwnerName)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(p => p.Region)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(p => p.Address)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(p => p.LicenseNumber)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(p => p.LicenseImageUrl)
                   .HasMaxLength(300);

            // 3. الحالة
            builder.Property(p => p.IsApproved)
                   .IsRequired();

            builder.Property(p => p.IsActive)
                   .IsRequired();

            builder.Property(p => p.RejectionReason)
                   .HasMaxLength(500);

            // 4. التاريخ
            builder.Property(p => p.CreatedAt)
                   .IsRequired();

            builder.Property(p => p.SuspendedAt);

            // 5. العلاقة مع ApplicationUser (من غير Navigation Property عكسي)
            builder.HasOne(p => p.User)                
                   .WithMany()                             
                   .HasForeignKey(p => p.UserId)          
                   .OnDelete(DeleteBehavior.Cascade);     
        }
    }
}