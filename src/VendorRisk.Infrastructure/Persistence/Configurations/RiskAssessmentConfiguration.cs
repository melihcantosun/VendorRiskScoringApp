using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
using System.Text.Json;
using VendorRisk.Domain.Entities;
using VendorRisk.Domain.Risk;
using VendorRisk.Domain.ValueObjects;

namespace VendorRisk.Infrastructure.Persistence.Configurations;

public sealed class RiskAssessmentConfiguration : IEntityTypeConfiguration<RiskAssessment>
{
    public void Configure(EntityTypeBuilder<RiskAssessment> builder)
    {
        builder.ToTable("RiskAssessments");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedOnAdd()
            .UseIdentityAlwaysColumn();

        builder.Property(x => x.VendorId)
            .IsRequired();

        builder.HasIndex(x => x.VendorId);

        builder.HasOne<Vendor>()
            .WithMany()
            .HasForeignKey(x => x.VendorId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(x => x.FinalScore)
            .HasConversion(
                vo => vo.Value,
                db => RiskScore.From(db)
            )
            .IsRequired();

        builder.Property(x => x.FinalLevel)
            .HasConversion<string>()
            .IsRequired();

        builder.Property(x => x.CalculatedAt)
            .IsRequired()
            .HasColumnName("calculated_at");

        builder.Property(x => x.Dimensions)
            .HasColumnType("jsonb")
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                v => JsonSerializer.Deserialize<DimensionRisk[]>(v, (JsonSerializerOptions?)null)!
            );

        builder.Property(x => x.GlobalReasons)
            .HasColumnType("jsonb")
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                v => JsonSerializer.Deserialize<string[]>(v, (JsonSerializerOptions?)null)!
            );

        builder.HasIndex(x => x.VendorId)
            .IsUnique(false);
    }
}
