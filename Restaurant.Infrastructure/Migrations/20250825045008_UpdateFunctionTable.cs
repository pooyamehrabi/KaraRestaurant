using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Restaurant.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateFunctionTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
		{
			migrationBuilder.CreateTable(
				name: "Function",
				columns: table => new
				{
					FunctionId = table.Column<int>(type: "int", nullable: false)
						.Annotation("SqlServer:Identity", "1, 1"),
					ParentId = table.Column<int>(type: "int", nullable: true),
					FunctionTitle = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
					Href = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
					IsActive = table.Column<bool>(type: "bit", nullable: false),
					IsMenu = table.Column<bool>(type: "bit", nullable: true)
				},
				constraints: table =>
				{
					table.PrimaryKey("PK_Function", x => x.FunctionId);
				});

			migrationBuilder.CreateTable(
				name: "RoleFunction",
				columns: table => new
				{
					RoleId = table.Column<int>(type: "int", nullable: false),
					FunctionId = table.Column<int>(type: "int", nullable: false)
				},
				constraints: table =>
				{
					table.PrimaryKey("PK_RoleFunction", x => new { x.RoleId, x.FunctionId });
					table.ForeignKey(
						name: "FK_RoleFunction_Function_FunctionId",
						column: x => x.FunctionId,
						principalTable: "Function",
						principalColumn: "FunctionId",
						onDelete: ReferentialAction.Cascade);
					table.ForeignKey(
						name: "FK_RoleFunction_Role_RoleId",
						column: x => x.RoleId,
						principalTable: "Role",
						principalColumn: "RoleId",
						onDelete: ReferentialAction.Cascade);
				});

			migrationBuilder.CreateTable(
				name: "UserFunction",
				columns: table => new
				{
					UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
					FunctionId = table.Column<int>(type: "int", nullable: false)
				},
				constraints: table =>
				{
					table.PrimaryKey("PK_UserFunction", x => new { x.UserId, x.FunctionId });
					table.ForeignKey(
						name: "FK_UserFunction_Function_FunctionId",
						column: x => x.FunctionId,
						principalTable: "Function",
						principalColumn: "FunctionId",
						onDelete: ReferentialAction.Cascade);
					table.ForeignKey(
						name: "FK_UserFunction_User_UserId",
						column: x => x.UserId,
						principalTable: "User",
						principalColumn: "UserId",
						onDelete: ReferentialAction.Cascade);
				});

			migrationBuilder.CreateIndex(
				name: "IX_RoleFunction_FunctionId",
				table: "RoleFunction",
				column: "FunctionId");

			migrationBuilder.CreateIndex(
				name: "IX_UserFunction_FunctionId",
				table: "UserFunction",
				column: "FunctionId");
		}

		/// <inheritdoc />
		protected override void Down(MigrationBuilder migrationBuilder)
        {
			migrationBuilder.DropTable(
				name: "RoleFunction");

			migrationBuilder.DropTable(
				name: "UserFunction");

			migrationBuilder.DropTable(
				name: "Function");
		}
    }
}
