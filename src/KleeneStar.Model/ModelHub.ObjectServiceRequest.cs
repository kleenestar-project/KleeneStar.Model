using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace KleeneStar.Model
{
    /// <summary>
    /// The service requests objects were ordered with.
    /// </summary>
    internal static partial class ModelHub
    {
        /// <summary>
        /// Returns the service request of an object.
        /// </summary>
        /// <param name="objectId">The object.</param>
        /// <returns>The record, or null for an object ordered with none.</returns>
        public static ObjectServiceRequest GetObjectServiceRequest(Guid objectId)
        {
            using var db = CreateDbContext();

            return db.ObjectServiceRequests.AsNoTracking().FirstOrDefault(x => x.ObjectId == objectId);
        }

        /// <summary>
        /// Stores the service request of an object.
        /// </summary>
        /// <param name="record">The record.</param>
        public static void Add(ObjectServiceRequest record)
        {
            using var db = CreateDbContext();

            db.ObjectServiceRequests.Add(record);
            db.SaveChanges();
        }
    }
}
