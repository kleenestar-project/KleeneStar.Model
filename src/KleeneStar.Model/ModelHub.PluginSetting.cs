using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace KleeneStar.Model
{
    /// <summary>
    /// The settings the plugins keep in the database.
    /// </summary>
    internal static partial class ModelHub
    {
        /// <summary>
        /// Returns a setting of a plugin.
        /// </summary>
        /// <param name="pluginId">The id of the plugin.</param>
        /// <param name="workspaceId">The workspace, or <see langword="null"/> for the installation.</param>
        /// <param name="name">The name of the setting.</param>
        /// <returns>The setting, or <see langword="null"/>.</returns>
        public static PluginSetting GetPluginSetting(string pluginId, Guid? workspaceId, string name)
        {
            using var db = CreateDbContext();

            return db.PluginSettings
                .AsNoTracking()
                .FirstOrDefault(x => x.PluginId == pluginId && x.WorkspaceId == workspaceId && x.Name == name);
        }

        /// <summary>
        /// Returns the settings of one name over all workspaces, the one of the installation
        /// included.
        /// </summary>
        /// <param name="pluginId">The id of the plugin.</param>
        /// <param name="name">The name of the setting.</param>
        /// <returns>The settings.</returns>
        public static IReadOnlyList<PluginSetting> GetPluginSettings(string pluginId, string name)
        {
            using var db = CreateDbContext();

            return [.. db.PluginSettings
                .AsNoTracking()
                .Where(x => x.PluginId == pluginId && x.Name == name)
                .OrderBy(x => x.RawId)];
        }

        /// <summary>
        /// Stores a setting of a plugin: adds it, or replaces its value.
        /// </summary>
        /// <param name="pluginId">The id of the plugin.</param>
        /// <param name="workspaceId">The workspace, or <see langword="null"/> for the installation.</param>
        /// <param name="name">The name of the setting.</param>
        /// <param name="value">The JSON document.</param>
        /// <param name="updatedById">The account that saves it, or <see langword="null"/>.</param>
        /// <returns>The stored setting.</returns>
        public static PluginSetting SetPluginSetting(string pluginId, Guid? workspaceId, string name, string value, Guid? updatedById)
        {
            return AddOrChange(db =>
            {
                var now = DateTime.UtcNow;
                var setting = db.PluginSettings.FirstOrDefault(x => x.PluginId == pluginId && x.WorkspaceId == workspaceId && x.Name == name);

                if (setting is null)
                {
                    setting = new PluginSetting { Id = PluginSetting.IdOf(pluginId, workspaceId, name), PluginId = pluginId, WorkspaceId = workspaceId, Name = name, Created = now };
                    db.PluginSettings.Add(setting);
                }

                setting.Value = value;
                setting.UpdatedById = updatedById;
                setting.Updated = now;
                db.SaveChanges();

                return setting;
            });
        }

        /// <summary>
        /// Removes a setting of a plugin.
        /// </summary>
        /// <param name="pluginId">The id of the plugin.</param>
        /// <param name="workspaceId">The workspace, or <see langword="null"/> for the installation.</param>
        /// <param name="name">The name of the setting.</param>
        /// <returns>The removed setting, or <see langword="null"/> when there was none.</returns>
        public static PluginSetting RemovePluginSetting(string pluginId, Guid? workspaceId, string name)
        {
            using var db = CreateDbContext();

            var setting = db.PluginSettings.FirstOrDefault(x => x.PluginId == pluginId && x.WorkspaceId == workspaceId && x.Name == name);

            if (setting is null)
            {
                return null;
            }

            db.PluginSettings.Remove(setting);
            db.SaveChanges();

            return setting;
        }
    }
}
