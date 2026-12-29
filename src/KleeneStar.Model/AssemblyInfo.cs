using System.Runtime.CompilerServices;

/// <summary>
/// Exposes this assembly’s internal types to the
/// “KleeneStar.Core” assembly.
/// </summary>
[assembly: InternalsVisibleTo("KleeneStar.Core")]
[assembly: InternalsVisibleTo("Kleenestar.Model.Test")]
[assembly: InternalsVisibleTo("KleeneStar.Core.Test")]
[assembly: InternalsVisibleTo("KleeneStar.Portal.Test")]

// the automation plugin keeps its rules and job queue in the model (ModelHub.Automation)
[assembly: InternalsVisibleTo("KleeneStar.Automation")]
[assembly: InternalsVisibleTo("KleeneStar.Automation.Test")]

// the integration plugin keeps its webhooks in the model (ModelHub.Webhook)
[assembly: InternalsVisibleTo("KleeneStar.Integration")]
[assembly: InternalsVisibleTo("KleeneStar.Integration.Test")]

// the mail plugin keeps its outbox in the model (ModelHub.Mail)
[assembly: InternalsVisibleTo("KleeneStar.Mail")]
[assembly: InternalsVisibleTo("KleeneStar.Mail.Test")]

// the calendar plugin keeps schedules, participants, bookings and calendar layers in the
// model (ModelHub.Appointment)
[assembly: InternalsVisibleTo("KleeneStar.Calendar")]
[assembly: InternalsVisibleTo("KleeneStar.Calendar.Test")]

// the poll plugin keeps the settings, options and votes of polls in the model (ModelHub.Poll)
[assembly: InternalsVisibleTo("KleeneStar.Poll")]
[assembly: InternalsVisibleTo("KleeneStar.Poll.Test")]

// the MCP server keeps its used confirmations in the model (ModelHub.Mcp)
[assembly: InternalsVisibleTo("KleeneStar.Mcp")]
[assembly: InternalsVisibleTo("KleeneStar.Mcp.Test")]

// the SCIM plugin keeps what an identity provider knows accounts and groups by in the model
// (ModelHub.Scim)
[assembly: InternalsVisibleTo("KleeneStar.Scim")]
[assembly: InternalsVisibleTo("KleeneStar.Scim.Test")]

// the Atlassian import keeps former issue keys as aliases (ModelHub.ObjectKeyAlias)
[assembly: InternalsVisibleTo("KleeneStar.Import.Atlas")]
[assembly: InternalsVisibleTo("KleeneStar.Import.Atlas.Test")]
