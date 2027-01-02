using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using WebExpress.WebIndex.Queries;

namespace KleeneStar.Model
{
    /// <summary>
    /// Represents the Entity Framework Core database context for the KleeneStar 
    /// application, providing access to the application's data entities and 
    /// database operations.
    /// </summary>
    public partial class KleeneStarDbContext : DbContext, IQueryContext
    {
        /// <summary>
        /// Gets or sets the collection of categories.
        /// </summary>
        public DbSet<Category> Categories { get; set; }

        /// <summary>
        /// Gets or sets the collection of workspaces.
        /// </summary>
        public DbSet<Workspace> Workspaces { get; set; }

        /// <summary>
        /// Gets or sets the collection of classes.
        /// </summary>
        public DbSet<Class> Classes { get; set; }

        /// <summary>
        /// Gets or sets the collection of fields.
        /// </summary>
        public DbSet<Field> Fields { get; set; }

        /// <summary>
        /// Gets or sets the class-specific field presentation overrides.
        /// </summary>
        public DbSet<FieldOverride> FieldOverrides { get; set; }

        /// <summary>
        /// Gets or sets the collection of security levels.
        /// </summary>
        public DbSet<SecurityLevel> SecurityLevels { get; set; }

        /// <summary>
        /// Gets or sets the collection of templates.
        /// </summary>
        public DbSet<Template> Templates { get; set; }

        /// <summary>
        /// Gets or sets the further classes the templates serve beside the class they are bound to.
        /// </summary>
        public DbSet<TemplateClass> TemplateClasses { get; set; }

        /// <summary>
        /// Gets or sets the template hierarchies: work structures offered beside the templates.
        /// </summary>
        public DbSet<TemplateHierarchy> TemplateHierarchies { get; set; }

        /// <summary>
        /// Gets or sets the nodes of the template hierarchies.
        /// </summary>
        public DbSet<TemplateHierarchyNode> TemplateHierarchyNodes { get; set; }

        /// <summary>
        /// Gets or sets the collection of forms.
        /// </summary>
        public DbSet<Form> Forms { get; set; }

        /// <summary>
        /// Gets or sets the collection of form tabs.
        /// </summary>
        public DbSet<FormTab> FormTabs { get; set; }

        /// <summary>
        /// Gets or sets the collection of form structural elements (groups and field references).
        /// </summary>
        public DbSet<FormElement> FormElements { get; set; }

        /// <summary>
        /// Gets or sets the unpublished drafts of form structures.
        /// </summary>
        public DbSet<FormDraft> FormDrafts { get; set; }

        /// <summary>
        /// Gets or sets the unpublished drafts of workflows.
        /// </summary>
        public DbSet<WorkflowDraft> WorkflowDrafts { get; set; }

        /// <summary>
        /// Gets or sets the collection of priorities.
        /// </summary>
        public DbSet<Priority> Priorities { get; set; }

        /// <summary>
        /// Gets or sets the collection of workflows.
        /// </summary>
        public DbSet<Workflow> Workflows { get; set; }

        /// <summary>
        /// Gets or sets the collection of workflow states.
        /// </summary>
        public DbSet<Status> Statuses { get; set; }

        /// <summary>
        /// Gets or sets the collection of status categories.
        /// </summary>
        public DbSet<StatusCategory> StatusCategories { get; set; }

        /// <summary>
        /// Gets or sets the collection of workflow transitions.
        /// </summary>
        public DbSet<Transition> Transitions { get; set; }

        /// <summary>
        /// Gets or sets the collection of objects.
        /// </summary>
        public DbSet<Object> Objects { get; set; }

        /// <summary>
        /// Gets or sets the collection of persisted object views (workspace tabs).
        /// </summary>
        public DbSet<ObjectView> ObjectViews { get; set; }

        /// <summary>
        /// Gets or sets the collection of Scrum sprints.
        /// </summary>
        public DbSet<Sprint> Sprints { get; set; }

        /// <summary>
        /// Gets or sets the collection of Scrum planning rows (the sprint and rank of an
        /// object).
        /// </summary>
        public DbSet<ObjectPlanning> ObjectPlannings { get; set; }

        /// <summary>
        /// Gets or sets the collection of field values associated with objects.
        /// </summary>
        public DbSet<Value> Values { get; set; }

        /// <summary>
        /// Gets or sets the append-only commit chains that record every change made to an
        /// object. The head of an object's chain always matches its <see cref="Values"/>.
        /// </summary>
        public DbSet<Commit> Commits { get; set; }

        /// <summary>
        /// Gets or sets the individual field modifications recorded inside the commits.
        /// </summary>
        public DbSet<Change> Changes { get; set; }

        /// <summary>
        /// Gets or sets the append-only, hash-chained audit log: one installation-wide sequence
        /// of every event worth reconstructing later, whoever or whatever caused it.
        /// </summary>
        public DbSet<AuditEvent> AuditEvents { get; set; }

        /// <summary>
        /// Gets or sets the attribute-level state changes recorded inside the audit events.
        /// </summary>
        public DbSet<AuditDelta> AuditDeltas { get; set; }

        /// <summary>
        /// Gets or sets the collection of typed directional links between objects.
        /// </summary>
        public DbSet<ObjectRelation> ObjectRelations { get; set; }

        /// <summary>
        /// Gets or sets the collection of relation definitions the links are classified by.
        /// </summary>
        public DbSet<ObjectRelationType> ObjectRelationTypes { get; set; }

        /// <summary>
        /// Gets or sets the collection of per-identity watch relationships on objects.
        /// </summary>
        public DbSet<ObjectWatcher> ObjectWatchers { get; set; }

        /// <summary>
        /// Gets or sets the collection of per-identity share relationships on objects.
        /// </summary>
        public DbSet<ObjectShare> ObjectShares { get; set; }

        /// <summary>
        /// Gets or sets the collection of tags (labels) attached to objects.
        /// </summary>
        public DbSet<ObjectTag> ObjectTags { get; set; }

        /// <summary>
        /// Gets or sets the unpublished working copies of the prose attributes of objects.
        /// At most one row per object.
        /// </summary>
        public DbSet<ObjectDraft> ObjectDrafts { get; set; }

        /// <summary>
        /// Gets or sets the collection of insights.
        /// </summary>
        public DbSet<Insight> Insights { get; set; }

        /// <summary>
        /// Gets or sets the collection of insight tabs.
        /// </summary>
        public DbSet<InsightView> InsightViews { get; set; }

        /// <summary>
        /// Gets or sets the collection of dashboard columns.
        /// </summary>
        public DbSet<DashboardColumn> DashboardColumns { get; set; }

        /// <summary>
        /// Gets or sets the collection of widgets.
        /// </summary>
        public DbSet<Widget> Widgets { get; set; }

        /// <summary>
        /// Gets or sets the collection of Kanban board layout configurations.
        /// </summary>
        public DbSet<KanbanBoard> KanbanBoards { get; set; }

        /// <summary>
        /// Gets or sets the collection of Kanban board columns.
        /// </summary>
        public DbSet<KanbanBoardColumn> KanbanBoardColumns { get; set; }

        /// <summary>
        /// Gets or sets the collection of Kanban board swimlanes.
        /// </summary>
        public DbSet<KanbanBoardSwimlane> KanbanBoardSwimlanes { get; set; }

        /// <summary>
        /// Gets or sets the collection of object-kind dashboard layout configurations.
        /// </summary>
        public DbSet<KindDashboard> KindDashboards { get; set; }

        /// <summary>
        /// Gets or sets the collection of object-kind dashboard columns.
        /// </summary>
        public DbSet<KindDashboardColumn> KindDashboardColumns { get; set; }

        /// <summary>
        /// Gets or sets the collection of object-kind dashboard widgets.
        /// </summary>
        public DbSet<KindDashboardWidget> KindDashboardWidgets { get; set; }

        /// <summary>
        /// Gets or sets the collection of tenants.
        /// </summary>
        public DbSet<Tenant> Tenants { get; set; }

        /// <summary>
        /// Gets or sets the collection of additional links shown in the app navigator.
        /// </summary>
        public DbSet<NavigatorLink> NavigatorLinks { get; set; }

        /// <summary>
        /// Gets or sets the maintenance notice of the installation. Holds a single record.
        /// </summary>
        public DbSet<Maintenance> Maintenances { get; set; }

        /// <summary>
        /// Gets or sets the branding of the installation: the title and the icon the application
        /// is presented under. A singleton, like the maintenance notice.
        /// </summary>
        public DbSet<Branding> Brandings { get; set; }

        /// <summary>
        /// Gets or sets the quickfilters the users defined themselves.
        /// </summary>
        public DbSet<CustomQuickfilter> CustomQuickfilters { get; set; }

        /// <summary>
        /// Gets or sets the hierarchy paths the users defined themselves.
        /// </summary>
        public DbSet<HierarchyPath> HierarchyPaths { get; set; }

        /// <summary>
        /// Gets or sets the service portals.
        /// </summary>
        public DbSet<ServicePortal> ServicePortals { get; set; }

        /// <summary>
        /// Gets or sets the organizations.
        /// </summary>
        public DbSet<Organization> Organizations { get; set; }

        /// <summary>
        /// Gets or sets the service requests objects were ordered with.
        /// </summary>
        public DbSet<ObjectServiceRequest> ObjectServiceRequests { get; set; }

        /// <summary>
        /// Gets or sets the shares with groups and organizations.
        /// </summary>
        public DbSet<ObjectAudienceShare> ObjectAudienceShares { get; set; }

        /// <summary>
        /// Gets or sets the imports of the workspaces.
        /// </summary>
        public DbSet<ImportDefinition> ImportDefinitions { get; set; }

        /// <summary>
        /// Gets or sets the runs of the imports.
        /// </summary>
        public DbSet<ImportRun> ImportRuns { get; set; }

        /// <summary>
        /// Gets or sets the objects the rows of the imports became.
        /// </summary>
        public DbSet<ImportLink> ImportLinks { get; set; }

        /// <summary>
        /// Gets or sets the group-to-policy grants the permission dialogs administer.
        /// </summary>
        public DbSet<PermissionAssignment> PermissionAssignments { get; set; }

        /// <summary>
        /// Gets or sets the collection of identities.
        /// </summary>
        public DbSet<Identity> Identities { get; set; }

        /// <summary>
        /// Gets or sets the collection of groups.
        /// </summary>
        public DbSet<Group> Groups { get; set; }

        /// <summary>
        /// Gets or sets the collection of SLA policies.
        /// </summary>
        public DbSet<SlaPolicy> SlaPolicies { get; set; }

        /// <summary>
        /// Gets or sets the collection of SLA targets attached to policies.
        /// </summary>
        public DbSet<SlaTarget> SlaTargets { get; set; }

        /// <summary>
        /// Gets or sets the collection of SLA scope rules attached to policies.
        /// </summary>
        public DbSet<SlaScopeRule> SlaScopeRules { get; set; }

        /// <summary>
        /// Gets or sets the collection of SLA escalation levels attached to policies.
        /// </summary>
        public DbSet<SlaEscalationLevel> SlaEscalationLevels { get; set; }

        /// <summary>
        /// Gets or sets the collection of calendars.
        /// </summary>
        public DbSet<Calendar> Calendars { get; set; }

        /// <summary>
        /// Gets or sets the collection of weekly business-hour slots attached to calendars.
        /// </summary>
        public DbSet<BusinessHourSlot> BusinessHourSlots { get; set; }

        /// <summary>
        /// Gets or sets the collection of holidays attached to calendars.
        /// </summary>
        public DbSet<Holiday> Holidays { get; set; }

        /// <summary>
        /// Gets or sets the collection of files attached to objects.
        /// </summary>
        public DbSet<Attachment> Attachments { get; set; }

        /// <summary>
        /// Gets or sets the collection of comments posted on objects.
        /// </summary>
        public DbSet<Comment> Comments { get; set; }

        /// <summary>
        /// Gets or sets the likes attached to comments.
        /// </summary>
        public DbSet<CommentLike> CommentLikes { get; set; }

        /// <summary>
        /// Gets or sets the emoji reactions attached to comments.
        /// </summary>
        public DbSet<CommentReaction> CommentReactions { get; set; }

        /// <summary>
        /// Gets or sets the per-identity generic session/preference entries.
        /// </summary>
        public DbSet<UserSession> UserSessions { get; set; }

        /// <summary>
        /// Gets or sets the WQL queries each identity has run, which the query prompts
        /// offer back as their history.
        /// </summary>
        public DbSet<WqlHistory> WqlHistories { get; set; }

        /// <summary>
        /// Gets or sets the devices and browsers currently signed in with an identity.
        /// </summary>
        public DbSet<IdentitySession> IdentitySessions { get; set; }

        /// <summary>
        /// Gets or sets the in-app notifications listed in the notification center.
        /// </summary>
        public DbSet<UserNotification> UserNotifications { get; set; }

        /// <summary>
        /// Gets or sets the personal access tokens the identities created for API access.
        /// </summary>
        public DbSet<AccessToken> AccessTokens { get; set; }

        /// <summary>
        /// Gets or sets the one-time links that set the password of an internal account.
        /// </summary>
        public DbSet<PasswordReset> PasswordResets { get; set; }

        /// <summary>
        /// Gets or sets the second factors of the internal accounts.
        /// </summary>
        public DbSet<SecondFactor> SecondFactors { get; set; }

        /// <summary>
        /// Gets or sets the one-time codes that stand in for a lost second factor.
        /// </summary>
        public DbSet<SecondFactorRecoveryCode> SecondFactorRecoveryCodes { get; set; }

        /// <summary>
        /// Gets or sets what the installation demands of a sign-in. Holds a single record.
        /// </summary>
        public DbSet<SignInPolicy> SignInPolicies { get; set; }

        /// <summary>
        /// Gets or sets the per-identity saved searches over the object model.
        /// </summary>
        public DbSet<SavedSearch> SavedSearches { get; set; }

        /// <summary>
        /// Gets or sets the per-identity workspace bookmarks (favorites and recent visits).
        /// </summary>
        public DbSet<WorkspaceBookmark> WorkspaceBookmarks { get; set; }

        /// <summary>
        /// Gets or sets the per-identity insight bookmarks (the favorite toggles of the insights menu).
        /// </summary>
        public DbSet<InsightBookmark> InsightBookmarks { get; set; }

        /// <summary>
        /// Gets or sets the per-identity object visits (recently opened objects).
        /// </summary>
        public DbSet<ObjectVisit> ObjectVisits { get; set; }

        /// <summary>
        /// Gets or sets the records of object creations, which make them idempotent and atomic.
        /// </summary>
        public DbSet<ObjectCreation> ObjectCreations { get; set; }

        /// <summary>
        /// Gets or sets the materialized paths of the objects (derived from the parent relation).
        /// </summary>
        public DbSet<ObjectPath> ObjectPaths { get; set; }

        /// <summary>
        /// Gets or sets the recursive operation runs.
        /// </summary>
        public DbSet<ObjectOperation> ObjectOperations { get; set; }

        /// <summary>
        /// Gets or sets the objects of the recursive operation runs.
        /// </summary>
        public DbSet<ObjectOperationItem> ObjectOperationItems { get; set; }



        /// <summary>
        /// Gets or sets the former keys of objects moved into another workspace.
        /// </summary>
        public DbSet<ObjectKeyAlias> ObjectKeyAliases { get; set; }

        /// <summary>
        /// Gets or sets the rules of the automation platform.
        /// </summary>
        public DbSet<AutomationRule> AutomationRules { get; set; }

        /// <summary>
        /// Gets or sets the persistent queue of automation jobs.
        /// </summary>
        public DbSet<AutomationJob> AutomationJobs { get; set; }

        /// <summary>
        /// Gets or sets the execution log of the automation jobs.
        /// </summary>
        public DbSet<AutomationJobStep> AutomationJobSteps { get; set; }

        /// <summary>
        /// Gets or sets the per-identity automation rule bookmarks (the favorites of the automation sidebar).
        /// </summary>
        public DbSet<AutomationRuleBookmark> AutomationRuleBookmarks { get; set; }

        /// <summary>
        /// Gets or sets the outbox of the mail plugin.
        /// </summary>
        public DbSet<MailMessage> MailMessages { get; set; }

        /// <summary>
        /// Gets or sets the used confirmations of the MCP server.
        /// </summary>
        public DbSet<McpConfirmation> McpConfirmations { get; set; }

        /// <summary>
        /// Gets or sets what identity providers know the accounts and groups by that they
        /// provision through SCIM.
        /// </summary>
        public DbSet<ScimLink> ScimLinks { get; set; }

        /// <summary>
        /// Gets or sets the intakes of incoming mail.
        /// </summary>
        public DbSet<MailInbox> MailInboxes { get; set; }

        /// <summary>
        /// Gets or sets the log of incoming mail.
        /// </summary>
        public DbSet<InboundMail> InboundMails { get; set; }

        /// <summary>
        /// Gets or sets the connections of the workspaces to other systems.
        /// </summary>
        public DbSet<Webhook> Webhooks { get; set; }

        /// <summary>
        /// Gets or sets the settings the plugins keep in the database.
        /// </summary>
        public DbSet<PluginSetting> PluginSettings { get; set; }

        /// <summary>
        /// Gets or sets the approval policies.
        /// </summary>
        public DbSet<ApprovalPolicy> ApprovalPolicies { get; set; }

        /// <summary>
        /// Gets or sets the approvals.
        /// </summary>
        public DbSet<Approval> Approvals { get; set; }

        /// <summary>
        /// Gets or sets the decisions taken on approvals.
        /// </summary>
        public DbSet<ApprovalDecision> ApprovalDecisions { get; set; }

        /// <summary>
        /// Gets or sets the schedules of appointments (kept by the calendar plugin).
        /// </summary>
        public DbSet<Appointment> Appointments { get; set; }

        /// <summary>
        /// Gets or sets the participants of appointments.
        /// </summary>
        public DbSet<AppointmentParticipant> AppointmentParticipants { get; set; }

        /// <summary>
        /// Gets or sets the resource bookings of appointments.
        /// </summary>
        public DbSet<AppointmentResource> AppointmentResources { get; set; }

        /// <summary>
        /// Gets or sets the further layers of workspace calendars.
        /// </summary>
        public DbSet<AppointmentCalendarSource> AppointmentCalendarSources { get; set; }

        /// <summary>
        /// Gets or sets the settings of polls (kept by the poll plugin).
        /// </summary>
        public DbSet<Poll> Polls { get; set; }

        /// <summary>
        /// Gets or sets the options of polls.
        /// </summary>
        public DbSet<PollOption> PollOptions { get; set; }

        /// <summary>
        /// Gets or sets the votes of polls.
        /// </summary>
        public DbSet<PollVote> PollVotes { get; set; }

        /// <summary>
        /// Initializes a new instance of the class using the specified options.
        /// </summary>
        /// <param name="options">
        /// The options to be used by the DbContext. Must not be null.
        /// </param>
        public KleeneStarDbContext(DbContextOptions<KleeneStarDbContext> options)
            : base(options)
        {
        }

        /// <summary>
        /// Configures the context beyond the options it was created with: the string
        /// comparisons WQL produces are rewritten into a translatable shape
        /// (<see cref="Interceptors.StringComparisonQueryInterceptor"/>), and every save advances
        /// the versions of the entity types it writes
        /// (<see cref="Interceptors.EntityVersionInterceptor"/>), whichever provider and factory
        /// built the options.
        /// </summary>
        /// <param name="optionsBuilder">The builder of the context options.</param>
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.AddInterceptors(
                Interceptors.StringComparisonQueryInterceptor.Instance,
                Interceptors.SelectionCardinalityInterceptor.Instance,
                Interceptors.EntityVersionInterceptor.Instance);
        }

        /// <summary>
        /// Configures the schema needed for the context by using the specified model builder.
        /// </summary>
        /// <param name="modelBuilder">
        /// The builder used to construct the model for the context. Provides configuration 
        /// of entity types, relationships, and database mappings.
        /// </param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(KleeneStarDbContext).Assembly);
        }
    }
}
