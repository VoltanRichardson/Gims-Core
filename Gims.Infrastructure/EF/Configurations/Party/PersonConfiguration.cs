using Gims.Core.Party;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gims.Infrastructure.EF.Configurations.Party
{
    public class PersonConfiguration : IEntityTypeConfiguration<Person>
    {
        public void Configure(EntityTypeBuilder<Person> builder)
        {
            builder.ToTable("Persons");

            builder.HasKey(p => p.PartyId);
            builder.Property(p => p.PartyId).ValueGeneratedNever();

            builder.Property(p => p.FirstName).IsRequired();
            builder.Property(p => p.LastName).IsRequired();
            builder.Property(p => p.DateOfBirth);

            // ContactInfo (owned value object)
            builder.OwnsOne(p => p.ContactInfo, ci =>
            {
               ci.Property(c => c.Email)
                  .IsRequired();

                ci.Property(c => c.Phone)
                  .IsRequired();

                // Address (owned inside ContactInfo)
                ci.OwnsOne(c => c.Address, addr =>
                {
                    addr.Property(a => a.Line1).IsRequired();
                    addr.Property(a => a.Line2);
                    addr.Property(a => a.City).IsRequired();
                    addr.Property(a => a.Country).IsRequired();
                });
            });
        }
    }
}
