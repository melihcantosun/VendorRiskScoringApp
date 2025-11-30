using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VendorRisk.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemoveUniqueVendorRiskIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_risk_assessments_vendor_id",
                table: "RiskAssessments");

            migrationBuilder.CreateIndex(
                name: "ix_risk_assessments_vendor_id",
                table: "RiskAssessments",
                column: "vendor_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_risk_assessments_vendor_id",
                table: "RiskAssessments");

            migrationBuilder.CreateIndex(
                name: "ix_risk_assessments_vendor_id",
                table: "RiskAssessments",
                column: "vendor_id",
                unique: true);
        }
    }
}
