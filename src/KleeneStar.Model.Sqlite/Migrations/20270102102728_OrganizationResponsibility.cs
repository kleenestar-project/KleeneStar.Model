using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KleeneStar.Model.Sqlite.Migrations;

/// <inheritdoc />
public partial class _20270102102728_OrganizationResponsibility : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Codes",
            table: "Organization",
            type: "TEXT",
            nullable: false,
            defaultValue: "[]");

        migrationBuilder.AddColumn<string>(
            name: "Responsibilities",
            table: "Organization",
            type: "TEXT",
            nullable: false,
            defaultValue: "");

        // the employee directory this takes the place of: which class named the line managers
        migrationBuilder.Sql("DELETE FROM \"PluginSetting\" WHERE \"Plugin\" = 'kleenestar.core' AND \"Name\" = 'employees';");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Codes",
            table: "Organization");

        migrationBuilder.DropColumn(
            name: "Responsibilities",
            table: "Organization");
    }
}
