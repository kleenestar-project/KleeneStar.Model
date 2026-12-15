using System;
using System.Text.Json.Serialization;
using WebExpress.WebIndex.WebAttribute;

namespace KleeneStar.Model.Entities
{
    /// <summary>
    /// Represents a reference to a field defined on the form's class or a base class.
    /// Optional local presentation overrides replace the label, help text and required flag
    /// while the stable field identifier continues to bind object values.
    /// </summary>
    public class FormFieldRefElement : FormElement
    {
        /// <summary>
        /// Gets or sets the local label override, or null to use the field definition.
        /// </summary>
        public string LabelOverride { get; set; }

        /// <summary>
        /// Gets or sets the local required override, or null to use the field definition.
        /// </summary>
        public bool? RequiredOverride { get; set; }

        /// <summary>
        /// Gets or sets the local help override, including an explicitly empty help text.
        /// </summary>
        public string HelpOverride { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the referenced field.
        /// </summary>
        [WqlIgnore]
        public Guid FieldId { get; set; }

        /// <summary>
        /// Gets or sets the referenced field navigation reference.
        /// </summary>
        [JsonIgnore]
        public Field Field { get; set; }
    }
}
