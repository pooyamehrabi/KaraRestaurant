using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Restaurant.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateOrganizationDeleteBehavior : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Person_Organization_OrganizationId",
                table: "Person");

            migrationBuilder.AddForeignKey(
                name: "FK_Person_Organization_OrganizationId",
                table: "Person",
                column: "OrganizationId",
                principalTable: "Organization",
                principalColumn: "OrganizationId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Person_Organization_OrganizationId",
                table: "Person");

            migrationBuilder.AddForeignKey(
                name: "FK_Person_Organization_OrganizationId",
                table: "Person",
                column: "OrganizationId",
                principalTable: "Organization",
                principalColumn: "OrganizationId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
