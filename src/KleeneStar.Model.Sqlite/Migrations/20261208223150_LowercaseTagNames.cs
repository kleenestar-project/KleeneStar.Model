using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KleeneStar.Model.Sqlite.Migrations;

/// <summary>
/// Brings the stored tags into the one spelling tags have from now on: trimmed and in lower
/// case (<c>ObjectTag.Normalize</c>). The schema does not change.
/// </summary>
/// <remarks>
/// Where an object carried a tag twice in different case ("Backend" and "backend"), only the
/// first of them is kept, since after lowering both the unique index on (Object, Name) would
/// refuse the pair. SQLite's <c>lower()</c> lowers ASCII letters only; a tag with other capital
/// letters keeps them in the database, is shown in lower case by the tag control all the same,
/// and is matched ignoring case wherever tags are compared.
/// </remarks>
public partial class _20261208223150_LowercaseTagNames : Migration
{
    /// <summary>
    /// Removes the tags that differ from another tag of the same object only in case or in
    /// surrounding blanks, then lowers and trims the names of the rest.
    /// </summary>
    /// <param name="migrationBuilder">The builder the statements are added to.</param>
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(
            """
            DELETE FROM "ObjectTag"
            WHERE "Id" NOT IN (
                SELECT MIN("Id") FROM "ObjectTag" GROUP BY "Object", lower(trim("Name"))
            );
            """);

        migrationBuilder.Sql(
            """
            UPDATE "ObjectTag"
            SET "Name" = lower(trim("Name"))
            WHERE "Name" <> lower(trim("Name"));
            """);
    }

    /// <summary>
    /// Leaves the tags as they are: the spelling they had before is not kept anywhere, and a
    /// tag in lower case is a valid tag under the earlier model too.
    /// </summary>
    /// <param name="migrationBuilder">The builder the statements would be added to.</param>
    protected override void Down(MigrationBuilder migrationBuilder)
    {
    }
}
