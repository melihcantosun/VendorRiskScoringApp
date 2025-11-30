using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using VendorRisk.Domain.Entities;

namespace VendorRisk.Infrastructure.Persistence.Configurations;

public sealed class VendorConfiguration : IEntityTypeConfiguration<Vendor>
{
    public void Configure(EntityTypeBuilder<Vendor> builder)
    {
        builder.ToTable("Vendors");

        builder.HasKey(v => v.Id);
        builder.Property(v => v.Id).ValueGeneratedOnAdd();
        builder.Ignore(v => v.LastRiskAssessment);

        builder.Property(v => v.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.OwnsOne(v => v.Profile, profile =>
        {
            profile.ToTable("VendorProfiles");

            profile.WithOwner().HasForeignKey("VendorId");

            profile.OwnsOne(p => p.FinancialHealth, fh =>
            {
                fh.Property(f => f.Value)
                    .HasColumnName("FinancialHealth")
                    .IsRequired();
            });

            profile.OwnsOne(p => p.SlaUptime, sla =>
            {
                sla.Property(s => s.Value)
                    .HasColumnName("SlaUptime")
                    .IsRequired();
            });

            profile.Property(p => p.MajorIncidentsLast12M)
                .HasColumnName("MajorIncidentsLast12M")
                .IsRequired();

            var certsConverter = new ValueConverter<IReadOnlyList<string>, string>(
                v => JsonSerializer.Serialize(v ?? Array.Empty<string>(), (JsonSerializerOptions?)null),
                v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null) ?? new List<string>());

            profile.Property(p => p.SecurityCerts)
                .HasConversion(certsConverter)
                .HasColumnType("jsonb")
                .HasColumnName("SecurityCerts")
                .IsRequired();

            profile.OwnsOne(p => p.Documents, docs =>
            {
                docs.Property(d => d.ContractValid)
                    .HasColumnName("ContractValid")
                    .IsRequired();

                docs.Property(d => d.PrivacyPolicyValid)
                    .HasColumnName("PrivacyPolicyValid")
                    .IsRequired();

                docs.Property(d => d.PentestReportValid)
                    .HasColumnName("PentestReportValid")
                    .IsRequired();
            });
        });

        builder.HasIndex(v => v.Name);
    }
}
