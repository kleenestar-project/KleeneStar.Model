using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Globalization;
using System.IO;
using System.Linq;

namespace KleeneStar.Model
{
    /// <summary>
    /// The number of rows a table holds.
    /// </summary>
    /// <param name="Name">The table.</param>
    /// <param name="Rows">The number of rows.</param>
    public sealed record DatabaseTable(string Name, long Rows);

    /// <summary>
    /// What the database in use says about itself.
    /// </summary>
    /// <param name="Connected">Whether the database answered.</param>
    /// <param name="Error">Why it did not, or null.</param>
    /// <param name="ServerVersion">The version of the database engine, or null.</param>
    /// <param name="File">The database file, or null when the database is none.</param>
    /// <param name="Size">The bytes of the database file and its journal, or null.</param>
    /// <param name="AppliedMigrations">The migrations applied, oldest first.</param>
    /// <param name="PendingMigrations">The migrations not yet applied.</param>
    /// <param name="Tables">The tables of the model with their rows, the fullest first.</param>
    public sealed record DatabaseDiagnostics
    (
        bool Connected,
        string Error,
        string ServerVersion,
        string File,
        long? Size,
        IReadOnlyList<string> AppliedMigrations,
        IReadOnlyList<string> PendingMigrations,
        IReadOnlyList<DatabaseTable> Tables
    );

    internal static partial class ModelHub
    {
        private static readonly string[] _secretKeys = ["password", "pwd", "secret", "token", "key"];

        /// <summary>
        /// Returns a connection string whose secret values are replaced by asterisks.
        /// </summary>
        /// <param name="connectionString">The connection string.</param>
        /// <returns>The masked text; a string that cannot be read is masked as a whole.</returns>
        public static string MaskConnectionString(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                return connectionString;
            }

            try
            {
                var builder = new DbConnectionStringBuilder { ConnectionString = connectionString };
                var secrets = builder.Keys.Cast<string>()
                    .Where(x => _secretKeys.Any(secret => x.Contains(secret, StringComparison.OrdinalIgnoreCase)))
                    .ToList();

                if (secrets.Count == 0)
                {
                    return connectionString;
                }

                foreach (var key in secrets)
                {
                    builder[key] = "*****";
                }

                return builder.ConnectionString;
            }
            catch (ArgumentException)
            {
                return "*****";
            }
        }

        /// <summary>
        /// Asks the database in use for its version, size, schema state and table sizes.
        /// </summary>
        /// <returns>The answer; a database that cannot be read is reported, not thrown.</returns>
        public static DatabaseDiagnostics Diagnose()
        {
            try
            {
                using var db = CreateDbContext();
                var connection = db.Database.GetDbConnection();

                db.Database.OpenConnection();

                var version = connection.ServerVersion;
                var file = IsSqlite && System.IO.File.Exists(connection.DataSource)
                    ? Path.GetFullPath(connection.DataSource)
                    : null;
                long? size = file is null
                    ? null
                    : new[] { file, file + "-wal" }.Where(System.IO.File.Exists).Sum(x => new FileInfo(x).Length);

                var applied = db.Database.GetAppliedMigrations().ToList();
                var pending = db.Database.GetPendingMigrations().ToList();

                return new DatabaseDiagnostics(true, null, version, file, size, applied, pending, CountRows(db));
            }
            catch (Exception ex) when (ex is DbException or InvalidOperationException or IOException)
            {
                return new DatabaseDiagnostics(false, ex.Message, null, null, null, [], [], []);
            }
        }

        /// <summary>
        /// Counts the rows of every table of the model.
        /// </summary>
        /// <param name="db">The context with an open connection.</param>
        /// <returns>The tables, the fullest first.</returns>
        private static List<DatabaseTable> CountRows(DbContext db)
        {
            var sql = db.GetService<ISqlGenerationHelper>();
            var tables = db.Model.GetEntityTypes()
                .Select(x => (Name: x.GetTableName(), Schema: x.GetSchema()))
                .Where(x => x.Name is not null)
                .Distinct()
                .ToList();
            var result = new List<DatabaseTable>();

            using var command = db.Database.GetDbConnection().CreateCommand();

            foreach (var table in tables)
            {
                // the names come from the model, never from a caller
                command.CommandText = "SELECT COUNT(*) FROM " + sql.DelimitIdentifier(table.Name, table.Schema);
                result.Add(new DatabaseTable(table.Name, Convert.ToInt64(command.ExecuteScalar(), CultureInfo.InvariantCulture)));
            }

            return [.. result.OrderByDescending(x => x.Rows).ThenBy(x => x.Name, StringComparer.Ordinal)];
        }
    }
}
