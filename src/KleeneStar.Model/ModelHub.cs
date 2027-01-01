using KleeneStar.Model.Settings;
using Microsoft.EntityFrameworkCore;
using System;
using WebExpress.WebCore;
using WebExpress.WebCore.WebApplication;
using WebExpress.WebCore.WebComponent;

namespace KleeneStar.Model
{
    /// <summary>
    /// Provides utility methods for working with the KleeneStar.
    /// </summary>
    internal static partial class ModelHub
    {
        /// <summary>
        /// Returns the shared instance of the component hub used for managing and coordinating application components.
        /// </summary>
        public static IComponentHub ComponentHub { get; set; }

        /// <summary>
        /// Returns the current application context, which provides access to application-wide services and configurations.
        /// </summary>
        public static IApplicationContext ApplicationContext { get; set; }

        /// <summary>
        /// Returns the current HTTP server context for the application.
        /// </summary>
        public static IHttpServerContext HttpServerContext { get; set; }

        /// <summary>
        /// Gets or sets the settings of the database connection, bound at start-up from the plugin's settings.
        /// </summary>
        public static DatabaseSettings DatabaseSettings { get; set; }

        /// <summary>
        /// Returns a new instance of the application's database context configured with 
        /// the current database settings.
        /// </summary>
        /// <remarks>
        /// Each access returns a separate instance. The caller is responsible for 
        /// disposing the returned context when it is no longer needed.
        /// </remarks>
        /// <returns>A new instance of db context.</returns>
        public static KleeneStarDbContext CreateDbContext()
        {
            if (DatabaseSettings == null)
            {
                throw new InvalidOperationException("DatabaseSettings has not been initialized.");
            }

            return KleeneStarDbContextFactory.Create(DatabaseSettings);
        }

        /// <summary>
        /// Runs a write that looks a row up and adds it when there is none.
        /// </summary>
        /// <remarks>
        /// Two requests that look at the same moment both find nothing, and the unique index
        /// refuses the row of the slower one. That one then runs again on a context of its own,
        /// finds the row of the other and changes it. The write must therefore do nothing but
        /// read and save through the context it is given.
        /// </remarks>
        /// <typeparam name="T">The type of the row.</typeparam>
        /// <param name="write">The write.</param>
        /// <returns>What the write returns.</returns>
        private static T AddOrChange<T>(Func<KleeneStarDbContext, T> write)
        {
            try
            {
                using var db = CreateDbContext();

                return write(db);
            }
            catch (DbUpdateException)
            {
                using var db = CreateDbContext();

                return write(db);
            }
        }
    }
}
