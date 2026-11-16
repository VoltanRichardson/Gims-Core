using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


//public class PolicyConfiguration : IEntityTypeConfiguration<PolicyEntity>
//{
//    public void Configure(EntityTypeBuilder<PolicyEntity> builder)
//    {
//        builder.ToTable("Policies");

//        builder.HasKey(p => p.Id);

//        builder.Property(p => p.Id)
//            .ValueGeneratedNever();

//        // -----------------------------------
//        // PolicyNumber (value object)
//        // -----------------------------------
//        builder.OwnsOne(p => p.PolicyNumber, pn =>
//        {
//            pn.Property(x => x.Value)
//                .HasColumnName("PolicyNumber")
//                .HasMaxLength(50)
//                .IsRequired();
//        });

//        // -----------------------------------
//        // Versions (collection)
//        // -----------------------------------
//        builder.OwnsMany(p => p.Versions, v =>
//        {
//            v.WithOwner().HasForeignKey("PolicyId");

//            v.Property<Guid>("Id");
//            v.HasKey("Id");

//            v.Property(x => x.VersionNumber)
//                .IsRequired();

//            v.Property(x => x.From)
//                .HasColumnName("EffectiveFrom")
//                .IsRequired();

//            v.Property(x => x.To)
//                .HasColumnName("EffectiveTo")
//                .IsRequired();

//            // -----------------------------------
//            // Snapshot
//            // -----------------------------------
//            v.OwnsOne(x => x.Snapshot, snapshot =>
//            {
//                snapshot.OwnsMany(s => s.Risks, r =>
//                {
//                    r.WithOwner().HasForeignKey("PolicyVersionId");

//                    r.Property<Guid>("Id");
//                    r.HasKey("Id");
//                });
//            });
//        });

//        // -----------------------------------
//        // Endorsements
//        // -----------------------------------
//        builder.OwnsMany(p => p.Endorsements, e =>
//        {
//            e.WithOwner().HasForeignKey("PolicyId");

//            e.Property<Guid>("Id");
//            e.HasKey("Id");

//            e.Property(x => x.Category).IsRequired();
//            e.Property(x => x.RequestedEffectiveDate).IsRequired();
//            e.Property(x => x.Reason).IsRequired();
//            e.Property(x => x.State).IsRequired();

//            // Phase 1 simplification
//            e.Ignore(x => x.Risks);
//        });
//    }
//}
