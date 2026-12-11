using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StourbridgeFc.Lucky7.Data.Migrations;

/// <inheritdoc />
public partial class _20261211133321_AddRegisteredUserBankDetails : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "bank_account_number",
            table: "registered_users",
            type: "character varying(8)",
            maxLength: 8,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "bank_account_reference",
            table: "registered_users",
            type: "text",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "bank_sort_code",
            table: "registered_users",
            type: "character varying(6)",
            maxLength: 6,
            nullable: false,
            defaultValue: "");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "bank_account_number",
            table: "registered_users");

        migrationBuilder.DropColumn(
            name: "bank_account_reference",
            table: "registered_users");

        migrationBuilder.DropColumn(
            name: "bank_sort_code",
            table: "registered_users");
    }
}
