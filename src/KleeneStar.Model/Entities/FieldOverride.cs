using System;
using WebExpress.WebIndex.WebAttribute;

namespace KleeneStar.Model.Entities
{
    /// <summary>
    /// Stores class-specific presentation values for a field without changing its identity.
    /// </summary>
    public class FieldOverride
    {
        /// <summary>
        /// Gets or sets the override identifier.
        /// </summary>
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>
        /// Gets or sets the class in which the values apply.
        /// </summary>
        [WqlIgnore]
        public Guid ClassId { get; set; }

        /// <summary>
        /// Gets or sets the canonical field identifier.
        /// </summary>
        [WqlIgnore]
        public Guid FieldId { get; set; }

        /// <summary>
        /// Gets or sets the display label, or null to inherit it.
        /// </summary>
        public string Label { get; set; }

        /// <summary>
        /// Gets or sets the required flag, or null to inherit it.
        /// </summary>
        public bool? Required { get; set; }

        /// <summary>
        /// Gets or sets the help text, or null to inherit it. An empty string hides inherited help.
        /// </summary>
        public string HelpText { get; set; }
    }
}
