using Gims.Core.Claims.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public sealed class ClaimHistoryConfiguration : IEntityTypeConfiguration<ClaimHistory>
{
    public void Configure(EntityTypeBuilder<ClaimHistory> builder)
    {
        builder.ToTable("ClaimHistories");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Actor)
               .HasMaxLength(256)
               .IsRequired();

        builder.Property(x => x.Notes)
               .HasMaxLength(4000);

        builder.Property(x => x.FromStatus)
               .HasConversion<int>();

        builder.Property(x => x.ToStatus)
               .HasConversion<int>();

        builder.Property(x => x.OccurredAtUtc)
               .IsRequired();

        builder.HasIndex(x => x.ClaimId);
    }
}
