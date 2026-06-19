using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TechMove.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddCostFieldsToServiceRequest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "DollarCost",
                table: "ServiceRequests",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "LocalCost",
                table: "ServiceRequests",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DollarCost",
                table: "ServiceRequests");

            migrationBuilder.DropColumn(
                name: "LocalCost",
                table: "ServiceRequests");
        }
    }
}
