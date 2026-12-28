using System;
using System.ComponentModel.DataAnnotations;
using WebExpress.WebIndex.WebAttribute;

namespace KleeneStar.Model.Entities
{
    /// <summary>
    /// A confirmation of the MCP server that was used. A confirmation carries its content
    /// itself, signed; only its use is stored, so that no replica accepts it a second time.
    /// </summary>
    public class McpConfirmation : IEntity
    {
        /// <summary>
        /// Gets or sets the database id.
        /// </summary>
        [IndexIgnore]
        [WqlIgnore]
        [Key]
        public int RawId { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier the confirmation was issued under.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets when the confirmation was used.
        /// </summary>
        public DateTime Used { get; set; }

        /// <summary>
        /// Gets or sets when the confirmation expires; the row is of no use afterwards.
        /// </summary>
        public DateTime Expires { get; set; }
    }
}
