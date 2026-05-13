using Gims.Core.Claims.Entities;
using Gims.Core.Claims.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gims.Infrastructure.EF.Configurations.Claims;

public sealed class ClaimConfiguration : IEntityTypeConfiguration<Claim>
{
    public void Configure(EntityTypeBuilder<Claim> builder)
    {
        builder.ToTable("Claims");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Status)
               .HasConversion<int>()
               .IsRequired();

        builder.Property(x => x.LossDate)
               .HasConversion(
                   v => v.ToDateTime(TimeOnly.MinValue),
                   v => DateOnly.FromDateTime(v))
               .IsRequired();

        builder.Property(x => x.PolicyNumber).HasMaxLength(64).IsRequired();
        builder.Property(x => x.IncidentTypeCode).HasMaxLength(64).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(2000).IsRequired();

        builder.Property(x => x.DenialReason).HasMaxLength(4000);
        builder.Property(x => x.AssessmentNotes).HasMaxLength(4000);
        builder.Property(x => x.CoverageInterpretationNotes).HasMaxLength(4000);
        builder.Property(x => x.AssessedBy).HasMaxLength(256);
    }
}