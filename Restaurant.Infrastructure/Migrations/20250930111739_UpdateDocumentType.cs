using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Restaurant.Infrastructure.Migrations
{
	public partial class UpdateDocumentType : Migration
	{
		protected override void Up(MigrationBuilder migrationBuilder)
		{
			// Drop FKs
			migrationBuilder.DropForeignKey(
				name: "FK_Remittance_DocumentType_DocumentTypeId",
				table: "Remittance");

			migrationBuilder.DropForeignKey(
				name: "FK_Receipt_DocumentType_DocumentTypeId",
				table: "Receipt");

			// Drop PK
			migrationBuilder.DropPrimaryKey(
				name: "PK_DocumentType",
				table: "DocumentType");

			// Drop old column
			migrationBuilder.DropColumn(
				name: "DocumentTypeId",
				table: "DocumentType");

			// Add new column with new type & identity
			migrationBuilder.AddColumn<int>(
				name: "DocumentTypeId",
				table: "DocumentType",
				type: "int",
				nullable: false,
				defaultValue: 0)
				.Annotation("SqlServer:Identity", "1, 1");

			// Alter columns in dependent tables
			migrationBuilder.AlterColumn<int>(
				name: "DocumentTypeId",
				table: "Remittance",
				type: "int",
				nullable: false,
				oldClrType: typeof(long),
				oldType: "bigint");

			migrationBuilder.AlterColumn<int>(
				name: "DocumentTypeId",
				table: "Receipt",
				type: "int",
				nullable: false,
				oldClrType: typeof(long),
				oldType: "bigint");

			// Add PK back
			migrationBuilder.AddPrimaryKey(
				name: "PK_DocumentType",
				table: "DocumentType",
				column: "DocumentTypeId");

			// Restore FKs
			migrationBuilder.AddForeignKey(
				name: "FK_Remittance_DocumentType_DocumentTypeId",
				table: "Remittance",
				column: "DocumentTypeId",
				principalTable: "DocumentType",
				principalColumn: "DocumentTypeId",
				onDelete: ReferentialAction.Cascade);

			migrationBuilder.AddForeignKey(
				name: "FK_Receipt_DocumentType_DocumentTypeId",
				table: "Receipt",
				column: "DocumentTypeId",
				principalTable: "DocumentType",
				principalColumn: "DocumentTypeId",
				onDelete: ReferentialAction.Cascade);
		}

		protected override void Down(MigrationBuilder migrationBuilder)
		{
			// Drop FKs
			migrationBuilder.DropForeignKey(
				name: "FK_Remittance_DocumentType_DocumentTypeId",
				table: "Remittance");

			migrationBuilder.DropForeignKey(
				name: "FK_Receipt_DocumentType_DocumentTypeId",
				table: "Receipt");

			// Drop PK
			migrationBuilder.DropPrimaryKey(
				name: "PK_DocumentType",
				table: "DocumentType");

			// Drop current column
			migrationBuilder.DropColumn(
				name: "DocumentTypeId",
				table: "DocumentType");

			// Recreate old bigint identity column
			migrationBuilder.AddColumn<long>(
				name: "DocumentTypeId",
				table: "DocumentType",
				type: "bigint",
				nullable: false,
				defaultValue: 0)
				.Annotation("SqlServer:Identity", "1, 1");

			// Alter dependent tables back to bigint
			migrationBuilder.AlterColumn<long>(
				name: "DocumentTypeId",
				table: "Remittance",
				type: "bigint",
				nullable: false,
				oldClrType: typeof(int),
				oldType: "int");

			migrationBuilder.AlterColumn<long>(
				name: "DocumentTypeId",
				table: "Receipt",
				type: "bigint",
				nullable: false,
				oldClrType: typeof(int),
				oldType: "int");

			// Restore PK
			migrationBuilder.AddPrimaryKey(
				name: "PK_DocumentType",
				table: "DocumentType",
				column: "DocumentTypeId");

			// Restore FKs
			migrationBuilder.AddForeignKey(
				name: "FK_Remittance_DocumentType_DocumentTypeId",
				table: "Remittance",
				column: "DocumentTypeId",
				principalTable: "DocumentType",
				principalColumn: "DocumentTypeId",
				onDelete: ReferentialAction.Cascade);

			migrationBuilder.AddForeignKey(
				name: "FK_Receipt_DocumentType_DocumentTypeId",
				table: "Receipt",
				column: "DocumentTypeId",
				principalTable: "DocumentType",
				principalColumn: "DocumentTypeId",
				onDelete: ReferentialAction.Cascade);
		}
	}
}
