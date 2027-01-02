using System;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;
using WebExpress.WebIndex.WebAttribute;

namespace KleeneStar.Model.Entities
{
    /// <summary>
    /// A setting a plugin keeps in the database: for the whole installation, or for one
    /// workspace.
    /// </summary>
    /// <remarks>
    /// An installation has one database and one migration history, so an optional plugin brings
    /// no table of its own. What it has to remember beside the objects, fields and states it
    /// works on is kept here as one JSON document per name. The record stays when the plugin is
    /// removed and is found again when it returns. Secrets do not belong here: they come from the
    /// settings of the server.
    /// </remarks>
    public class PluginSetting : IEntity
    {
        /// <summary>
        /// Gets or sets the database id.
        /// </summary>
        [IndexIgnore]
        [WqlIgnore]
        [Key]
        public int RawId { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the setting.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the id of the plugin the setting belongs to, for example
        /// <c>kleenestar.core</c>.
        /// </summary>
        public string PluginId { get; set; }

        /// <summary>
        /// Gets or sets the workspace the setting is made for, or <see langword="null"/> for the
        /// whole installation.
        /// </summary>
        [WqlIgnore]
        public Guid? WorkspaceId { get; set; }

        /// <summary>
        /// Gets or sets the name of the setting, unique within its plugin and workspace.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the value, a JSON document only the plugin reads.
        /// </summary>
        public string Value { get; set; }

        /// <summary>
        /// Gets or sets the account that saved the setting last, or <see langword="null"/> when
        /// no account did.
        /// </summary>
        [WqlIgnore]
        public Guid? UpdatedById { get; set; }

        /// <summary>
        /// Gets or sets when the setting was created (UTC).
        /// </summary>
        public DateTime Created { get; set; }

        /// <summary>
        /// Gets or sets when the setting was saved last (UTC).
        /// </summary>
        public DateTime Updated { get; set; }

        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        public PluginSetting()
        {
            Id = Guid.NewGuid();
        }

        /// <summary>
        /// Answers the id a setting is stored under, derived from what names it.
        /// </summary>
        /// <remarks>
        /// A unique index takes two empty workspaces for different ones, so it does not keep two
        /// requests from adding the same setting of the installation at once. They add it under
        /// the same id, and the index of the ids refuses the second.
        /// </remarks>
        /// <param name="pluginId">The id of the plugin.</param>
        /// <param name="workspaceId">The workspace, or <see langword="null"/> for the installation.</param>
        /// <param name="name">The name of the setting.</param>
        /// <returns>The id.</returns>
        public static Guid IdOf(string pluginId, Guid? workspaceId, string name)
        {
            return new Guid(SHA256.HashData(Encoding.UTF8.GetBytes($"kleenestar.pluginsetting:{pluginId}\n{workspaceId}\n{name}")).AsSpan(0, 16));
        }
    }
}
