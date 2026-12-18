using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KleeneStar.Model.Sqlite.Migrations;

/// <inheritdoc />
public partial class _20261218214719_RenameSavedSearchStarredToFavorite : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "Starred",
            table: "SavedSearch",
            newName: "Favorite");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "Favorite",
            table: "SavedSearch",
            newName: "Starred");
    }
}
