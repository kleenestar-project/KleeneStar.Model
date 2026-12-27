using System;

namespace KleeneStar.Model.Entities
{
    /// <summary>
    /// The service request an object was ordered with in the portal.
    /// </summary>
    public class ObjectServiceRequest
    {
        /// <summary>
        /// Gets or sets the database id.
        /// </summary>
        public int RawId { get; set; }

        /// <summary>
        /// Gets or sets the object.
        /// </summary>
        public Guid ObjectId { get; set; }

        /// <summary>
        /// Gets or sets the template of the service request. It may no longer exist.
        /// </summary>
        public Guid TemplateId { get; set; }

        /// <summary>
        /// Gets or sets the name the service request had, which stays when it is removed.
        /// </summary>
        public string Name { get; set; }
    }
}
