using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Restaurant.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateOrganization : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Organization_Restaurant_RestaurantId",
                table: "Organization");

            migrationBuilder.DropIndex(
                name: "IX_Person_OrganizationId",
                table: "Person");

            migrationBuilder.DropIndex(
                name: "IX_Organization_RestaurantId",
                table: "Organization");

            migrationBuilder.DropColumn(
                name: "RestaurantId",
                table: "Organization");

            migrationBuilder.CreateIndex(
                name: "IX_Restaurant_OrganizationId",
                table: "Restaurant",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_Person_OrganizationId",
                table: "Person",
                column: "OrganizationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Restaurant_Organization_OrganizationId",
                table: "Restaurant",
                column: "OrganizationId",
                principalTable: "Organization",
                principalColumn: "OrganizationId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Restaurant_Organization_OrganizationId",
                table: "Restaurant");

            migrationBuilder.DropIndex(
                name: "IX_Restaurant_OrganizationId",
                table: "Restaurant");

            migrationBuilder.DropIndex(
                name: "IX_Person_OrganizationId",
                table: "Person");

            migrationBuilder.AddColumn<Guid>(
                name: "RestaurantId",
                table: "Organization",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Person_OrganizationId",
                table: "Person",
                column: "OrganizationId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Organization_RestaurantId",
                table: "Organization",
                column: "RestaurantId");

            migrationBuilder.AddForeignKey(
                name: "FK_Organization_Restaurant_RestaurantId",
                table: "Organization",
                column: "RestaurantId",
                principalTable: "Restaurant",
                principalColumn: "RestaurantId");
        }
    }
}
