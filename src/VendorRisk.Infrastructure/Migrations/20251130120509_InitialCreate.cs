using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace VendorRisk.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Vendors",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_vendors", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "RiskAssessments",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    vendor_id = table.Column<int>(type: "integer", nullable: false),
                    final_score = table.Column<double>(type: "double precision", nullable: false),
                    final_level = table.Column<string>(type: "text", nullable: false),
                    calculated_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dimensions = table.Column<string>(type: "jsonb", nullable: false),
                    global_reasons = table.Column<string>(type: "jsonb", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_risk_assessments", x => x.id);
                    table.ForeignKey(
                        name: "fk_risk_assessments_vendors_vendor_id",
                        column: x => x.vendor_id,
                        principalTable: "Vendors",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VendorProfiles",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false),
                    FinancialHealth = table.Column<int>(type: "integer", nullable: false),
                    SlaUptime = table.Column<int>(type: "integer", nullable: false),
                    MajorIncidentsLast12M = table.Column<int>(type: "integer", nullable: false),
                    SecurityCerts = table.Column<string>(type: "jsonb", nullable: false),
                    ContractValid = table.Column<bool>(type: "boolean", nullable: false),
                    PrivacyPolicyValid = table.Column<bool>(type: "boolean", nullable: false),
                    PentestReportValid = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_vendor_profiles", x => x.id);
                    table.ForeignKey(
                        name: "fk_vendor_profiles_vendors_id",
                        column: x => x.id,
                        principalTable: "Vendors",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_risk_assessments_vendor_id",
                table: "RiskAssessments",
                column: "vendor_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_vendors_name",
                table: "Vendors",
                column: "name");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RiskAssessments");

            migrationBuilder.DropTable(
                name: "VendorProfiles");

            migrationBuilder.DropTable(
                name: "Vendors");
        }
    }
}
