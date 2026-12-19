using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Restaurant.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateFunctionTable2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<bool>(
                name: "IsMenu",
                table: "Function",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

			migrationBuilder.AddColumn<DateTime>(
				name: "Created",
				table: "Function",
				type: "datetime2",
				nullable: false,
				defaultValueSql: "GETDATE()");

			migrationBuilder.AddColumn<Guid>(
				name: "CreatedBy",
				table: "Function",
				type: "uniqueidentifier",
				nullable: false,
				defaultValueSql: "NEWID()");

			migrationBuilder.AddColumn<DateTime>(
				name: "LastModified",
				table: "Function",
				type: "datetime2",
				nullable: true);

			migrationBuilder.AddColumn<Guid>(
				name: "LastModifiedBy",
				table: "Function",
				type: "uniqueidentifier",
				nullable: true);
		}

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<bool>(
                name: "IsMenu",
                table: "Function",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

			migrationBuilder.DropColumn(
				name: "Created",
				table: "Function");

			migrationBuilder.DropColumn(
				name: "CreatedBy",
				table: "Function");

			migrationBuilder.DropColumn(
				name: "LastModified",
				table: "Function");

			migrationBuilder.DropColumn(
				name: "LastModifiedBy",
				table: "Function");
		}
    }
}
