using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using WebExpress.WebIndex.WebAttribute;

namespace KleeneStar.Model.Entities
{
    /// <summary>
    /// A rule of the automation platform: when something happens to an object (the trigger) and
    /// the object matches (the condition), do something (the actions).
    /// </summary>
    /// <remarks>
    /// <para>
    /// A rule belongs to a workspace and applies to the objects of all its classes, or of some
    /// (<see cref="ClassIds"/>). It is not tied to a kind: an issue, an asset, a document - any
    /// object can be assigned, moved, commented, escalated or decomposed by a rule.
    /// </para>
    /// <para>
    /// The trigger is a key of the open trigger catalog (<c>object.created</c>,
    /// <c>transition.executed</c>, <c>schedule</c>, …) with an optional parameter - the target
    /// state of a transition, the interval of a schedule. The condition is a WQL expression over
    /// the object. The actions are a small flow, one statement per line (<c>assign agent</c>,
    /// <c>if object.Impact = "High"</c> … <c>end</c>, <c>for each task in children</c> …
    /// <c>end</c>), validated when the rule is saved and executed by a job of its own.
    /// </para>
    /// <para>
    /// A rule is inherited like a class: along the base chain of its workspace, as far as its
    /// <see cref="AccessModifier"/> reaches, unless a derived workspace overrides it
    /// (<see cref="InheritedId"/>) and it is not <see cref="Sealed"/>.
    /// </para>
    /// </remarks>
    public class AutomationRule : IEntity
    {
        /// <summary>
        /// Gets or sets the database id.
        /// </summary>
        [IndexIgnore]
        [WqlIgnore]
        [Key]
        public int RawId { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the rule.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the rule.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the description of the rule.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets whether the rule reacts.
        /// </summary>
        public AutomationRuleState State { get; set; }

        /// <summary>
        /// Gets or sets the workspace whose objects the rule applies to.
        /// </summary>
        [WqlIgnore]
        public Guid WorkspaceId { get; set; }

        /// <summary>
        /// Gets or sets the classes the rule is narrowed to; empty for every class of the
        /// workspace. A rule of a class also covers the classes derived from it.
        /// </summary>
        [WqlIgnore]
        public List<Guid> ClassIds { get; set; } = [];

        /// <summary>
        /// Gets or sets the key of the trigger in the trigger catalog.
        /// </summary>
        public string Trigger { get; set; }

        /// <summary>
        /// Gets or sets the parameter of the trigger, or <c>null</c>.
        /// </summary>
        public string TriggerParameter { get; set; }

        /// <summary>
        /// Gets or sets the WQL condition an object has to meet, or <c>null</c> for every object.
        /// </summary>
        public string Condition { get; set; }

        /// <summary>
        /// Gets or sets the action script, one action per line.
        /// </summary>
        public string Actions { get; set; }

        /// <summary>
        /// Gets or sets the identity the rule acts as - the author of its comments, the actor of
        /// its transitions - or <c>null</c> to act as its creator.
        /// </summary>
        [WqlIgnore]
        public Guid? RunAsId { get; set; }

        /// <summary>
        /// Gets or sets the identity that created the rule.
        /// </summary>
        [WqlIgnore]
        public Guid? CreatedById { get; set; }

        /// <summary>
        /// Gets or sets how far the rule reaches into the workspaces derived from its own: a
        /// private rule acts in its workspace only, a protected one also in the workspaces that
        /// inherit from it within a shared tenant, an internal one in those of the tenant, a
        /// public one in every derived workspace.
        /// </summary>
        /// <remarks>
        /// The same modifier and the same reach as a class's: a rule is inherited along the
        /// workspace's base chain exactly where a class of its workspace would be. Persisted as
        /// the ordinal; a rule stored before the column existed is private.
        /// </remarks>
        public WorkspaceAccessModifier AccessModifier { get; set; }

        /// <summary>
        /// Gets or sets whether a derived workspace may not override the rule: a sealed rule
        /// acts there as written and cannot be replaced or switched off below.
        /// </summary>
        public bool Sealed { get; set; }

        /// <summary>
        /// Gets or sets the inherited rule this rule overrides, or <c>null</c> for a rule of its
        /// own.
        /// </summary>
        /// <remarks>
        /// An override takes the place of the inherited rule in its workspace and in the
        /// workspaces derived from it; a disabled override switches the inherited rule off there.
        /// It is no foreign key: when the inherited rule is removed, its overrides stay as rules
        /// of their own.
        /// </remarks>
        [WqlIgnore]
        public Guid? InheritedId { get; set; }

        /// <summary>
        /// Gets or sets the next time a scheduled rule is evaluated, or <c>null</c>.
        /// </summary>
        public DateTime? NextRun { get; set; }

        /// <summary>
        /// Gets or sets the date and time the rule was created.
        /// </summary>
        public DateTime Created { get; set; }

        /// <summary>
        /// Gets or sets the date and time the rule was updated.
        /// </summary>
        public DateTime Updated { get; set; }
    }

    /// <summary>
    /// Whether an <see cref="AutomationRule"/> reacts. Persisted as the ordinal.
    /// </summary>
    public enum AutomationRuleState
    {
        /// <summary>The rule reacts to its trigger.</summary>
        Active,

        /// <summary>The rule is kept but reacts to nothing.</summary>
        Disabled
    }
}
