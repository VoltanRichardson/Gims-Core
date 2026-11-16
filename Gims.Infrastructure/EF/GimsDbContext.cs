using Gims.Core.Claims.Entities;
using Gims.Core.Party;
using Gims.Core.Policy.Entities.Policy;             // Policy, PolicyVersion, Snapshot, RiskItem
using Gims.Core.Policy.Entities.PolicyEndorsement;  // Endorsements
using Gims.Core.Policy.PolicyHolders;               // PolicyHolder (correct folder)
using Gims.Core.SysMan.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;


namespace Gims.Infrastructure.EF
{
    public class GimsDbContext
        : IdentityDbContext<GimsUser, GimsUserRole, string>
    {
        public GimsDbContext(DbContextOptions<GimsDbContext> options)
            : base(options)
        {
        }

        public DbSet<GimsModule> Modules { get; set; } = default!;
        public DbSet<GimsRoleModule> RoleModules { get; set; } = default!;
        public DbSet<Claim> Claims { get; set; } = default!;
        public DbSet<ClaimHistory> ClaimHistories { get; set; } = default!;
        public DbSet<Policy> Policies { get; set; } = default!;
        public DbSet<PolicyHolder> PolicyHolders { get; set; } = default!;
        public DbSet<PolicyVersion> PolicyVersions { get; set; } = default!;
        // Owned types — no DbSet for Endorsements or RiskItem

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ===========================
            // Policy (ENTITY)
            // ===========================
            var policyBuilder = modelBuilder.Entity<Policy>();

            policyBuilder.ToTable("Policies");

            policyBuilder.HasKey(p => p.Id);
            policyBuilder.Property(p => p.Id).ValueGeneratedNever();

            policyBuilder.Property(p => p.PolicyNumber).IsRequired();
            policyBuilder.Property(p => p.ProductCode).IsRequired();
            policyBuilder.Property(p => p.TermType).HasConversion<int>().IsRequired();
            policyBuilder.Property(p => p.Status).HasConversion<int>().IsRequired();
            policyBuilder.Property(p => p.CreatedDate).IsRequired();

            policyBuilder.HasOne(p => p.PolicyHolder)
                         .WithMany()
                         .HasForeignKey("PolicyHolderId")
                         .OnDelete(DeleteBehavior.Restrict);

            // Versions
            policyBuilder.HasMany(p => p.Versions)
                         .WithOne()
                         .HasForeignKey("PolicyId")
                         .OnDelete(DeleteBehavior.Restrict);

            // Endorsements (owned)
            policyBuilder.OwnsMany<Endorsement>(p => p.Endorsements, endorsement =>
            {
                endorsement.ToTable("PolicyEndorsements");

                endorsement.HasKey(e => e.Id);
                endorsement.Property(e => e.Id).ValueGeneratedNever();

                endorsement.Property(e => e.Category).HasConversion<int>().IsRequired();
                endorsement.Property(e => e.Type).HasConversion<int>().IsRequired();
                endorsement.Property(e => e.RequestedEffectiveDate).IsRequired();
                endorsement.Property(e => e.Reason).IsRequired();
                endorsement.Property(e => e.IsApproved).IsRequired();
                endorsement.Property(e => e.IsEffective).IsRequired();

                endorsement.Property(e => e.SelectedTreatyId);
                endorsement.Property(e => e.SelectedTreatyVersionId);
                endorsement.Property(e => e.RiskGroup);
            });

            // ===========================
            // PolicyVersion (ENTITY)
            // ===========================
            var versionBuilder = modelBuilder.Entity<PolicyVersion>();

            versionBuilder.ToTable("PolicyVersions");

            versionBuilder.HasKey(v => v.Id);
            versionBuilder.Property(v => v.Id).ValueGeneratedNever();

            versionBuilder.Property(v => v.VersionNumber).IsRequired();
            versionBuilder.Property(v => v.EffectiveFrom).IsRequired();
            versionBuilder.Property(v => v.EffectiveTo).IsRequired();
            versionBuilder.Property(v => v.Id).IsRequired();

            // Snapshot (owned type)
            versionBuilder.OwnsOne(v => v.Snapshot, snapshot =>
            {
                snapshot.Property(s => s.TreatyVersion)
                    .HasColumnName("TreatyVersion");

                snapshot.Property(s => s.Allocation)
                    .HasColumnName("Allocation");

                snapshot.Property(s => s.FinancialState)
                    .HasColumnName("FinancialState")
                    .HasConversion<int>();
            });

            // Risks (owned collection)
            versionBuilder.OwnsMany(v => v.Risks, risks =>
            {
                risks.ToTable("PolicyVersionRisks");

                risks.HasKey(r => r.Id);
                risks.Property(r => r.Id).ValueGeneratedNever();

                risks.Property(r => r.Description).IsRequired();
                risks.Property(r => r.SumInsured).HasPrecision(18, 2);
            });
        }
    }
}

