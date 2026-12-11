using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StourbridgeFc.Lucky7.Data.Migrations;

/// <inheritdoc />
public partial class _20261211133530_SetNewBankDetailsFieldsAsNullable : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "bank_sort_code",
            table: "registered_users",
            type: "character varying(6)",
            maxLength: 6,
            nullable: true,
            oldClrType: typeof(string),
            oldType: "character varying(6)",
            oldMaxLength: 6);

        migrationBuilder.AlterColumn<string>(
            name: "bank_account_number",
            table: "registered_users",
            type: "character varying(8)",
            maxLength: 8,
            nullable: true,
            oldClrType: typeof(string),
            oldType: "character varying(8)",
            oldMaxLength: 8);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "bank_sort_code",
            table: "registered_users",
            type: "character varying(6)",
            maxLength: 6,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "character varying(6)",
            oldMaxLength: 6,
            oldNullable: true);

        migrationBuilder.AlterColumn<string>(
            name: "bank_account_number",
            table: "registered_users",
            type: "character varying(8)",
            maxLength: 8,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "character varying(8)",
            oldMaxLength: 8,
            oldNullable: true);
    }
}
