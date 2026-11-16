using Gims.Core.Party;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class OrganizationConfiguration : IEntityTypeConfiguration<Organization>
{
    public void Configure(EntityTypeBuilder<Organization> builder)
    {
        builder.ToTable("Organizations");

        //builder.HasKey(p => p.PartyId);

        builder.OwnsOne(p => p.Address, a =>
        {
            a.Property(x => x.Line1).HasColumnName("AddressLine1");
            a.Property(x => x.Line2).HasColumnName("AddressLine2");
            a.Property(x => x.City).HasColumnName("City");
            a.Property(x => x.Country).HasColumnName("Country");
        });

        builder.OwnsOne(p => p.ContactInfo, ci =>
        {
            ci.Property(x => x.Email).HasColumnName("Email");
            ci.Property(x => x.Phone).HasColumnName("Phone");
        });
    }
}