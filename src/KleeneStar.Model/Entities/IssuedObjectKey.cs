using System;

namespace KleeneStar.Model.Entities
{
    /// <summary>
    /// An object key that has been given out. It outlives its object, so that a deleted object's
    /// key never names another one: old links and mails stay unambiguous.
    /// </summary>
    public class IssuedObjectKey
    {
        /// <summary>
        /// Gets or sets the database id.
        /// </summary>
        public int RawId { get; set; }

        /// <summary>
        /// Gets or sets the key, e.g. <c>SD-18</c>.
        /// </summary>
        public string Key { get; set; }

        /// <summary>
        /// Gets or sets when the key was given out.
        /// </summary>
        public DateTime Created { get; set; }
    }
}
