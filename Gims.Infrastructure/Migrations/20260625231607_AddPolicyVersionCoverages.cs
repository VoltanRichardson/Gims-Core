using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gims.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPolicyVersionCoverages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Snapshot_Allocation_Ceded",
                table: "PolicyVersions");

            migrationBuilder.DropColumn(
                name: "Snapshot_Allocation_Gross",
                table: "PolicyVersions");

            migrationBuilder.DropColumn(
                name: "Snapshot_Allocation_Retained",
                table: "PolicyVersions");

            migrationBuilder.AddColumn<int>(
                name: "EndorsementType",
                table: "PolicyEndorsements",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "PolicyHolderIdentifier",
                table: "Policies",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PolicyHolderName",
                table: "Policies",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PolicyHolderType",
                table: "Policies",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProductCode",
                table: "Policies",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "TermType",
                table: "Policies",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "PolicyVersionCoverages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CoverageTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SumInsured = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Premium = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PolicyVersionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PolicyVersionCoverages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PolicyVersionCoverages_PolicyVersions_PolicyVersionId",
                        column: x => x.PolicyVersionId,
                        principalTable: "PolicyVersions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PolicyVersionCoverages_PolicyVersionId",
                table: "PolicyVersionCoverages",
                column: "PolicyVersionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PolicyVersionCoverages");

            migrationBuilder.DropColumn(
                name: "EndorsementType",
                table: "PolicyEndorsements");

            migrationBuilder.DropColumn(
                name: "PolicyHolderIdentifier",
                table: "Policies");

            migrationBuilder.DropColumn(
                name: "PolicyHolderName",
                table: "Policies");

            migrationBuilder.DropColumn(
                name: "PolicyHolderType",
                table: "Policies");

            migrationBuilder.DropColumn(
                name: "ProductCode",
                table: "Policies");

            migrationBuilder.DropColumn(
                name: "TermType",
                table: "Policies");

            migrationBuilder.AddColumn<decimal>(
                name: "Snapshot_Allocation_Ceded",
                table: "PolicyVersions",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Snapshot_Allocation_Gross",
                table: "PolicyVersions",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Snapshot_Allocation_Retained",
                table: "PolicyVersions",
                type: "decimal(18,2)",
                nullable: true);
        }
    }
}
