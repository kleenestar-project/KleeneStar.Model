using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KleeneStar.Model.Sqlite.Migrations;

/// <inheritdoc />
public partial class _20270102120212_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "AuditEvent",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Sequence = table.Column<long>(type: "INTEGER", nullable: false),
                Timestamp = table.Column<DateTime>(type: "TEXT", nullable: false),
                Origin = table.Column<int>(type: "INTEGER", nullable: false),
                Category = table.Column<int>(type: "INTEGER", nullable: false),
                Action = table.Column<int>(type: "INTEGER", nullable: false),
                Outcome = table.Column<int>(type: "INTEGER", nullable: false),
                Severity = table.Column<int>(type: "INTEGER", nullable: false),
                Actor = table.Column<Guid>(type: "TEXT", nullable: true),
                ActorName = table.Column<string>(type: "TEXT", nullable: true),
                Agent = table.Column<string>(type: "TEXT", nullable: true),
                ClientAddress = table.Column<string>(type: "TEXT", nullable: true),
                TargetType = table.Column<int>(type: "INTEGER", nullable: false),
                Target = table.Column<Guid>(type: "TEXT", nullable: true),
                TargetKey = table.Column<string>(type: "TEXT", nullable: true),
                TargetRevision = table.Column<int>(type: "INTEGER", nullable: true),
                Correlation = table.Column<Guid>(type: "TEXT", nullable: false),
                Causation = table.Column<Guid>(type: "TEXT", nullable: true),
                PreviousHash = table.Column<string>(type: "TEXT", maxLength: 64, nullable: true),
                Hash = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AuditEvent", x => x.Id);
                table.UniqueConstraint("AK_AuditEvent_Guid", x => x.Guid);
            });

        migrationBuilder.CreateTable(
            name: "AutomationJob",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Rule = table.Column<Guid>(type: "TEXT", nullable: false),
                Object = table.Column<Guid>(type: "TEXT", nullable: false),
                Trigger = table.Column<string>(type: "TEXT", maxLength: 64, nullable: true),
                Deduplication = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                Depth = table.Column<int>(type: "INTEGER", nullable: false),
                State = table.Column<int>(type: "INTEGER", nullable: false),
                Attempts = table.Column<int>(type: "INTEGER", nullable: false),
                CompletedActions = table.Column<int>(type: "INTEGER", nullable: false),
                Actions = table.Column<string>(type: "TEXT", nullable: true),
                Workspace = table.Column<Guid>(type: "TEXT", nullable: true),
                Event = table.Column<string>(type: "TEXT", nullable: true),
                Journal = table.Column<string>(type: "TEXT", nullable: true),
                NextAttempt = table.Column<DateTime>(type: "TEXT", nullable: false),
                LockedBy = table.Column<string>(type: "TEXT", maxLength: 128, nullable: true),
                LockedUntil = table.Column<DateTime>(type: "TEXT", nullable: true),
                LastError = table.Column<string>(type: "TEXT", nullable: true),
                Version = table.Column<Guid>(type: "TEXT", nullable: false),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AutomationJob", x => x.Id);
                table.UniqueConstraint("AK_AutomationJob_Guid", x => x.Guid);
            });

        migrationBuilder.CreateTable(
            name: "Branding",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Title = table.Column<string>(type: "TEXT", maxLength: 64, nullable: true),
                Icon = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                WelcomeText = table.Column<string>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Branding", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Category",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Category", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Commit",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Object = table.Column<Guid>(type: "TEXT", nullable: false),
                ObjectKey = table.Column<string>(type: "TEXT", nullable: true),
                Parent = table.Column<Guid>(type: "TEXT", nullable: true),
                Number = table.Column<int>(type: "INTEGER", nullable: false),
                Type = table.Column<int>(type: "INTEGER", nullable: false),
                CreatedBy = table.Column<Guid>(type: "TEXT", nullable: true),
                CreatedByName = table.Column<string>(type: "TEXT", nullable: true),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false),
                Message = table.Column<string>(type: "TEXT", nullable: true),
                Origin = table.Column<int>(type: "INTEGER", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Commit", x => x.Id);
                table.UniqueConstraint("AK_Commit_Guid", x => x.Guid);
            });

        migrationBuilder.CreateTable(
            name: "Group",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: true),
                State = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Group", x => x.Id);
                table.UniqueConstraint("AK_Group_Guid", x => x.Guid);
            });

        migrationBuilder.CreateTable(
            name: "InboundMail",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                MessageId = table.Column<string>(type: "TEXT", maxLength: 512, nullable: false),
                Folder = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                Sender = table.Column<string>(type: "TEXT", maxLength: 320, nullable: true),
                Subject = table.Column<string>(type: "TEXT", maxLength: 998, nullable: true),
                Raw = table.Column<byte[]>(type: "BLOB", nullable: true),
                State = table.Column<int>(type: "INTEGER", nullable: false),
                Reason = table.Column<string>(type: "TEXT", maxLength: 512, nullable: true),
                InboxId = table.Column<Guid>(type: "TEXT", nullable: true),
                ObjectId = table.Column<Guid>(type: "TEXT", nullable: true),
                CommentId = table.Column<Guid>(type: "TEXT", nullable: true),
                Attempts = table.Column<int>(type: "INTEGER", nullable: false),
                NextAttempt = table.Column<DateTime>(type: "TEXT", nullable: false),
                Version = table.Column<Guid>(type: "TEXT", nullable: false),
                Received = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_InboundMail", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "IssuedObjectKey",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Key = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_IssuedObjectKey", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "KanbanBoard",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                View = table.Column<Guid>(type: "TEXT", nullable: false),
                Workspace = table.Column<Guid>(type: "TEXT", nullable: false),
                Kind = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                Filter = table.Column<string>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_KanbanBoard", x => x.Id);
                table.UniqueConstraint("AK_KanbanBoard_Guid", x => x.Guid);
            });

        migrationBuilder.CreateTable(
            name: "KindDashboard",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                View = table.Column<Guid>(type: "TEXT", nullable: false),
                Workspace = table.Column<Guid>(type: "TEXT", nullable: false),
                Kind = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_KindDashboard", x => x.Id);
                table.UniqueConstraint("AK_KindDashboard_Guid", x => x.Guid);
            });

        migrationBuilder.CreateTable(
            name: "MailMessage",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Key = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                Recipients = table.Column<string>(type: "TEXT", maxLength: 4096, nullable: false),
                Subject = table.Column<string>(type: "TEXT", maxLength: 998, nullable: true),
                Body = table.Column<string>(type: "TEXT", nullable: true),
                Source = table.Column<string>(type: "TEXT", maxLength: 64, nullable: true),
                Workspace = table.Column<Guid>(type: "TEXT", nullable: true),
                Object = table.Column<Guid>(type: "TEXT", nullable: true),
                State = table.Column<int>(type: "INTEGER", nullable: false),
                Attempts = table.Column<int>(type: "INTEGER", nullable: false),
                NextAttempt = table.Column<DateTime>(type: "TEXT", nullable: false),
                LockedBy = table.Column<string>(type: "TEXT", maxLength: 128, nullable: true),
                LockedUntil = table.Column<DateTime>(type: "TEXT", nullable: true),
                Version = table.Column<Guid>(type: "TEXT", nullable: false),
                LastError = table.Column<string>(type: "TEXT", maxLength: 2048, nullable: true),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Sent = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MailMessage", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Maintenance",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Enabled = table.Column<bool>(type: "INTEGER", nullable: false),
                Message = table.Column<string>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Maintenance", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "McpConfirmation",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Used = table.Column<DateTime>(type: "TEXT", nullable: false),
                Expires = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_McpConfirmation", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "NavigatorLink",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Icon = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                Name = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: true),
                Uri = table.Column<string>(type: "TEXT", maxLength: 2048, nullable: false),
                Ordinal = table.Column<int>(type: "INTEGER", nullable: false),
                State = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_NavigatorLink", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ObjectCreation",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Key = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                Template = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: true),
                RootObject = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: true),
                State = table.Column<int>(type: "INTEGER", nullable: false),
                Objects = table.Column<string>(type: "TEXT", nullable: true),
                Relations = table.Column<string>(type: "TEXT", nullable: true),
                Error = table.Column<string>(type: "TEXT", nullable: true),
                Identity = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: true),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Finished = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ObjectCreation", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ObjectOperation",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Key = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                Kind = table.Column<string>(type: "TEXT", maxLength: 16, nullable: false),
                Mode = table.Column<string>(type: "TEXT", maxLength: 16, nullable: true),
                Root = table.Column<Guid>(type: "TEXT", nullable: false),
                Workspace = table.Column<Guid>(type: "TEXT", nullable: false),
                Reference = table.Column<Guid>(type: "TEXT", nullable: true),
                TargetWorkspace = table.Column<Guid>(type: "TEXT", nullable: true),
                Options = table.Column<string>(type: "TEXT", nullable: true),
                State = table.Column<int>(type: "INTEGER", nullable: false),
                Total = table.Column<int>(type: "INTEGER", nullable: false),
                Done = table.Column<int>(type: "INTEGER", nullable: false),
                Error = table.Column<string>(type: "TEXT", nullable: true),
                Identity = table.Column<Guid>(type: "TEXT", nullable: true),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false),
                Finished = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ObjectOperation", x => x.Id);
                table.UniqueConstraint("AK_ObjectOperation_Guid", x => x.Guid);
            });

        migrationBuilder.CreateTable(
            name: "ObjectRelationType",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Key = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                Label = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                InverseLabel = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                Symmetric = table.Column<bool>(type: "INTEGER", nullable: false),
                System = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                TargetClasses = table.Column<string>(type: "TEXT", nullable: true),
                Cardinality = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                Effect = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                Active = table.Column<bool>(type: "INTEGER", nullable: false),
                Icon = table.Column<string>(type: "TEXT", maxLength: 64, nullable: true),
                Order = table.Column<int>(type: "INTEGER", nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: true),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ObjectRelationType", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Organization",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: true),
                Parent = table.Column<Guid>(type: "TEXT", nullable: true),
                Tenants = table.Column<string>(type: "TEXT", nullable: true),
                Groups = table.Column<string>(type: "TEXT", nullable: true),
                Identities = table.Column<string>(type: "TEXT", nullable: true),
                Codes = table.Column<string>(type: "TEXT", nullable: false),
                Responsibilities = table.Column<string>(type: "TEXT", nullable: false),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Organization", x => x.Id);
                table.UniqueConstraint("AK_Organization_Guid", x => x.Guid);
            });

        migrationBuilder.CreateTable(
            name: "ServicePortal",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Key = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: true),
                Icon = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                Background = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                Active = table.Column<bool>(type: "INTEGER", nullable: false),
                Tenants = table.Column<string>(type: "TEXT", nullable: true),
                Groups = table.Column<string>(type: "TEXT", nullable: true),
                KnowledgeClasses = table.Column<string>(type: "TEXT", nullable: true),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ServicePortal", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "SignInPolicy",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                SecondFactorRequired = table.Column<bool>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SignInPolicy", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "StatusCategory",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: true),
                Icon = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                Color = table.Column<string>(type: "TEXT", maxLength: 9, nullable: true),
                IsDefault = table.Column<bool>(type: "INTEGER", nullable: false),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_StatusCategory", x => x.Id);
                table.UniqueConstraint("AK_StatusCategory_Guid", x => x.Guid);
            });

        migrationBuilder.CreateTable(
            name: "Tenant",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Icon = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                Name = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: true),
                State = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Tenant", x => x.Id);
                table.UniqueConstraint("AK_Tenant_Guid", x => x.Guid);
            });

        migrationBuilder.CreateTable(
            name: "AuditDelta",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Event = table.Column<Guid>(type: "TEXT", nullable: false),
                Kind = table.Column<int>(type: "INTEGER", nullable: false),
                Attribute = table.Column<string>(type: "TEXT", nullable: false),
                AttributeRef = table.Column<Guid>(type: "TEXT", nullable: true),
                ValueKind = table.Column<int>(type: "INTEGER", nullable: false),
                OldValue = table.Column<string>(type: "TEXT", nullable: true),
                NewValue = table.Column<string>(type: "TEXT", nullable: true),
                Ordinal = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 0)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AuditDelta", x => x.Id);
                table.ForeignKey(
                    name: "FK_AuditDelta_AuditEvent_Event",
                    column: x => x.Event,
                    principalTable: "AuditEvent",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AutomationJobStep",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Job = table.Column<Guid>(type: "TEXT", nullable: false),
                Path = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                Line = table.Column<int>(type: "INTEGER", nullable: false),
                Kind = table.Column<string>(type: "TEXT", maxLength: 64, nullable: true),
                Object = table.Column<Guid>(type: "TEXT", nullable: true),
                Outcome = table.Column<int>(type: "INTEGER", nullable: false),
                Message = table.Column<string>(type: "TEXT", maxLength: 2048, nullable: true),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AutomationJobStep", x => x.Id);
                table.ForeignKey(
                    name: "FK_AutomationJobStep_AutomationJob_Job",
                    column: x => x.Job,
                    principalTable: "AutomationJob",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Change",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Commit = table.Column<Guid>(type: "TEXT", nullable: false),
                Field = table.Column<Guid>(type: "TEXT", nullable: true),
                Name = table.Column<string>(type: "TEXT", maxLength: 400, nullable: false),
                OldValue = table.Column<string>(type: "TEXT", nullable: true),
                NewValue = table.Column<string>(type: "TEXT", nullable: true),
                Ordinal = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 0)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Change", x => x.Id);
                table.ForeignKey(
                    name: "FK_Change_Commit_Commit",
                    column: x => x.Commit,
                    principalTable: "Commit",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "GroupPolicy",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                GroupId = table.Column<int>(type: "INTEGER", nullable: false),
                Policy = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_GroupPolicy", x => x.Id);
                table.ForeignKey(
                    name: "FK_GroupPolicy_Group_GroupId",
                    column: x => x.GroupId,
                    principalTable: "Group",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "KanbanBoardColumn",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                Color = table.Column<string>(type: "TEXT", maxLength: 32, nullable: true),
                Position = table.Column<int>(type: "INTEGER", nullable: false),
                Category = table.Column<Guid>(type: "TEXT", nullable: true),
                Statuses = table.Column<string>(type: "TEXT", maxLength: 2048, nullable: true),
                Key = table.Column<string>(type: "TEXT", maxLength: 64, nullable: true),
                Board = table.Column<Guid>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_KanbanBoardColumn", x => x.Id);
                table.ForeignKey(
                    name: "FK_KanbanBoardColumn_KanbanBoard_Board",
                    column: x => x.Board,
                    principalTable: "KanbanBoard",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "KanbanBoardSwimlane",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                Color = table.Column<string>(type: "TEXT", maxLength: 32, nullable: true),
                Filter = table.Column<string>(type: "TEXT", nullable: true),
                Position = table.Column<int>(type: "INTEGER", nullable: false),
                Class = table.Column<Guid>(type: "TEXT", nullable: true),
                Key = table.Column<string>(type: "TEXT", maxLength: 64, nullable: true),
                Board = table.Column<Guid>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_KanbanBoardSwimlane", x => x.Id);
                table.ForeignKey(
                    name: "FK_KanbanBoardSwimlane_KanbanBoard_Board",
                    column: x => x.Board,
                    principalTable: "KanbanBoard",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "KindDashboardColumn",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                Size = table.Column<string>(type: "TEXT", maxLength: 64, nullable: true),
                Color = table.Column<string>(type: "TEXT", maxLength: 32, nullable: true),
                Position = table.Column<int>(type: "INTEGER", nullable: false),
                Key = table.Column<string>(type: "TEXT", maxLength: 64, nullable: true),
                Board = table.Column<Guid>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_KindDashboardColumn", x => x.Id);
                table.UniqueConstraint("AK_KindDashboardColumn_Guid", x => x.Guid);
                table.ForeignKey(
                    name: "FK_KindDashboardColumn_KindDashboard_Board",
                    column: x => x.Board,
                    principalTable: "KindDashboard",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ObjectOperationItem",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Operation = table.Column<Guid>(type: "TEXT", nullable: false),
                Object = table.Column<Guid>(type: "TEXT", nullable: false),
                Position = table.Column<int>(type: "INTEGER", nullable: false),
                Done = table.Column<bool>(type: "INTEGER", nullable: false),
                Result = table.Column<Guid>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ObjectOperationItem", x => x.Id);
                table.ForeignKey(
                    name: "FK_ObjectOperationItem_ObjectOperation_Operation",
                    column: x => x.Operation,
                    principalTable: "ObjectOperation",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Identity",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                Email = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                Icon = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                State = table.Column<int>(type: "INTEGER", nullable: false),
                UserName = table.Column<string>(type: "TEXT", maxLength: 64, nullable: true),
                EmailVerified = table.Column<bool>(type: "INTEGER", nullable: false),
                Bio = table.Column<string>(type: "TEXT", maxLength: 1024, nullable: true),
                PhoneCountry = table.Column<string>(type: "TEXT", maxLength: 8, nullable: true),
                Phone = table.Column<string>(type: "TEXT", maxLength: 64, nullable: true),
                Website = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                Location = table.Column<string>(type: "TEXT", maxLength: 128, nullable: true),
                Position = table.Column<string>(type: "TEXT", maxLength: 128, nullable: true),
                Language = table.Column<string>(type: "TEXT", maxLength: 16, nullable: true),
                TimeZone = table.Column<string>(type: "TEXT", maxLength: 64, nullable: true),
                DateFormat = table.Column<string>(type: "TEXT", maxLength: 32, nullable: true),
                WeekStart = table.Column<int>(type: "INTEGER", nullable: false),
                Role = table.Column<string>(type: "TEXT", maxLength: 128, nullable: true),
                RoleSince = table.Column<DateTime>(type: "TEXT", nullable: true),
                Department = table.Column<string>(type: "TEXT", maxLength: 128, nullable: true),
                CostCenter = table.Column<string>(type: "TEXT", maxLength: 64, nullable: true),
                PersonnelNumber = table.Column<string>(type: "TEXT", maxLength: 64, nullable: true),
                Deputy = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: true),
                Tenant = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: true),
                PasswordHash = table.Column<string>(type: "TEXT", maxLength: 512, nullable: true),
                PasswordChanged = table.Column<DateTime>(type: "TEXT", nullable: true),
                PasswordChangeRequired = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false),
                AuthenticationSource = table.Column<string>(type: "TEXT", maxLength: 64, nullable: true),
                ExternalSubject = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                CredentialsRevoked = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Identity", x => x.Id);
                table.UniqueConstraint("AK_Identity_Guid", x => x.Guid);
                table.ForeignKey(
                    name: "FK_Identity_Identity_Deputy",
                    column: x => x.Deputy,
                    principalTable: "Identity",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Identity_Tenant_Tenant",
                    column: x => x.Tenant,
                    principalTable: "Tenant",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "KindDashboardWidget",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 64, nullable: true),
                Type = table.Column<string>(type: "TEXT", maxLength: 64, nullable: true),
                Color = table.Column<string>(type: "TEXT", maxLength: 32, nullable: true),
                Params = table.Column<string>(type: "TEXT", nullable: true),
                Position = table.Column<int>(type: "INTEGER", nullable: false),
                Column = table.Column<Guid>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_KindDashboardWidget", x => x.Id);
                table.ForeignKey(
                    name: "FK_KindDashboardWidget_KindDashboardColumn_Column",
                    column: x => x.Column,
                    principalTable: "KindDashboardColumn",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AccessToken",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Owner = table.Column<Guid>(type: "TEXT", nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                Prefix = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                TokenId = table.Column<string>(type: "TEXT", maxLength: 64, nullable: true),
                TokenHash = table.Column<string>(type: "TEXT", maxLength: 512, nullable: true),
                Scopes = table.Column<string>(type: "TEXT", maxLength: 512, nullable: true),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                LastUsed = table.Column<DateTime>(type: "TEXT", nullable: true),
                Expires = table.Column<DateTime>(type: "TEXT", nullable: true),
                Revoked = table.Column<bool>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AccessToken", x => x.Id);
                table.ForeignKey(
                    name: "FK_AccessToken_Identity_Owner",
                    column: x => x.Owner,
                    principalTable: "Identity",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "CustomQuickfilter",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                ViewKey = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                ContextKey = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                Query = table.Column<string>(type: "TEXT", nullable: false),
                Owner = table.Column<Guid>(type: "TEXT", nullable: false),
                Shared = table.Column<bool>(type: "INTEGER", nullable: false),
                Ordinal = table.Column<int>(type: "INTEGER", nullable: false),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CustomQuickfilter", x => x.Id);
                table.ForeignKey(
                    name: "FK_CustomQuickfilter_Identity_Owner",
                    column: x => x.Owner,
                    principalTable: "Identity",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "HierarchyPath",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                ViewKey = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                ContextKey = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                Levels = table.Column<string>(type: "TEXT", nullable: false),
                Owner = table.Column<Guid>(type: "TEXT", nullable: false),
                SharedWith = table.Column<string>(type: "TEXT", nullable: true),
                SharedEditWith = table.Column<string>(type: "TEXT", nullable: true),
                Ordinal = table.Column<int>(type: "INTEGER", nullable: false),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_HierarchyPath", x => x.Id);
                table.ForeignKey(
                    name: "FK_HierarchyPath_Identity_Owner",
                    column: x => x.Owner,
                    principalTable: "Identity",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "IdentityGroupMembership",
            columns: table => new
            {
                IdentityId = table.Column<int>(type: "INTEGER", nullable: false),
                GroupId = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_IdentityGroupMembership", x => new { x.IdentityId, x.GroupId });
                table.ForeignKey(
                    name: "FK_IdentityGroupMembership_Group_GroupId",
                    column: x => x.GroupId,
                    principalTable: "Group",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_IdentityGroupMembership_Identity_IdentityId",
                    column: x => x.IdentityId,
                    principalTable: "Identity",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "IdentitySession",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Owner = table.Column<Guid>(type: "TEXT", nullable: false),
                Device = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                Client = table.Column<string>(type: "TEXT", maxLength: 128, nullable: true),
                Mobile = table.Column<bool>(type: "INTEGER", nullable: false),
                Location = table.Column<string>(type: "TEXT", maxLength: 128, nullable: true),
                IpAddress = table.Column<string>(type: "TEXT", maxLength: 64, nullable: true),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                LastActive = table.Column<DateTime>(type: "TEXT", nullable: false),
                Grant = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                Expires = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_IdentitySession", x => x.Id);
                table.ForeignKey(
                    name: "FK_IdentitySession_Identity_Owner",
                    column: x => x.Owner,
                    principalTable: "Identity",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Insight",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                Type = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false, defaultValue: "dashboard"),
                Query = table.Column<string>(type: "TEXT", nullable: true),
                Icon = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                Description = table.Column<string>(type: "TEXT", nullable: true),
                State = table.Column<int>(type: "INTEGER", nullable: false),
                Creator = table.Column<Guid>(type: "TEXT", nullable: true),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Insight", x => x.Id);
                table.UniqueConstraint("AK_Insight_Guid", x => x.Guid);
                table.ForeignKey(
                    name: "FK_Insight_Identity_Creator",
                    column: x => x.Creator,
                    principalTable: "Identity",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.SetNull);
            });

        migrationBuilder.CreateTable(
            name: "PasswordReset",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Identity = table.Column<Guid>(type: "TEXT", nullable: false),
                IssuedBy = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: true),
                TokenHash = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Expires = table.Column<DateTime>(type: "TEXT", nullable: false),
                Used = table.Column<DateTime>(type: "TEXT", nullable: true),
                RemovesSecondFactor = table.Column<bool>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PasswordReset", x => x.Id);
                table.ForeignKey(
                    name: "FK_PasswordReset_Identity_Identity",
                    column: x => x.Identity,
                    principalTable: "Identity",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "PermissionAssignment",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Group = table.Column<Guid>(type: "TEXT", nullable: true),
                Identity = table.Column<Guid>(type: "TEXT", nullable: true),
                Organization = table.Column<Guid>(type: "TEXT", nullable: true),
                Policy = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                Scope = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                ScopeId = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PermissionAssignment", x => x.Id);
                table.ForeignKey(
                    name: "FK_PermissionAssignment_Group_Group",
                    column: x => x.Group,
                    principalTable: "Group",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_PermissionAssignment_Identity_Identity",
                    column: x => x.Identity,
                    principalTable: "Identity",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_PermissionAssignment_Organization_Organization",
                    column: x => x.Organization,
                    principalTable: "Organization",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.SetNull);
            });

        migrationBuilder.CreateTable(
            name: "SavedSearch",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: true),
                Query = table.Column<string>(type: "TEXT", nullable: true),
                Columns = table.Column<string>(type: "TEXT", nullable: true),
                Owner = table.Column<Guid>(type: "TEXT", nullable: false),
                SharedWith = table.Column<string>(type: "TEXT", nullable: true),
                SharedEditWith = table.Column<string>(type: "TEXT", nullable: true),
                Favorite = table.Column<bool>(type: "INTEGER", nullable: false),
                LastUsed = table.Column<DateTime>(type: "TEXT", nullable: false),
                State = table.Column<int>(type: "INTEGER", nullable: false),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SavedSearch", x => x.Id);
                table.ForeignKey(
                    name: "FK_SavedSearch_Identity_Owner",
                    column: x => x.Owner,
                    principalTable: "Identity",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ScimLink",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Connection = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                Identity = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: true),
                Group = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: true),
                ExternalId = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                GivenName = table.Column<string>(type: "TEXT", maxLength: 128, nullable: true),
                FamilyName = table.Column<string>(type: "TEXT", maxLength: 128, nullable: true),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false),
                Deleted = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ScimLink", x => x.Id);
                table.ForeignKey(
                    name: "FK_ScimLink_Group_Group",
                    column: x => x.Group,
                    principalTable: "Group",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_ScimLink_Identity_Identity",
                    column: x => x.Identity,
                    principalTable: "Identity",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "SecondFactor",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Identity = table.Column<Guid>(type: "TEXT", nullable: false),
                Secret = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                PendingSecret = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                Activated = table.Column<DateTime>(type: "TEXT", nullable: true),
                LastStep = table.Column<long>(type: "INTEGER", nullable: false),
                Failures = table.Column<int>(type: "INTEGER", nullable: false),
                LockedUntil = table.Column<DateTime>(type: "TEXT", nullable: true),
                Revision = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SecondFactor", x => x.Id);
                table.UniqueConstraint("AK_SecondFactor_Guid", x => x.Guid);
                table.ForeignKey(
                    name: "FK_SecondFactor_Identity_Identity",
                    column: x => x.Identity,
                    principalTable: "Identity",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "UserNotification",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Owner = table.Column<Guid>(type: "TEXT", nullable: false),
                Actor = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: true),
                TitleKey = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                MessageKey = table.Column<string>(type: "TEXT", maxLength: 512, nullable: false),
                Subject = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                TargetUri = table.Column<string>(type: "TEXT", maxLength: 512, nullable: true),
                SubjectIcon = table.Column<string>(type: "TEXT", maxLength: 512, nullable: true),
                Read = table.Column<bool>(type: "INTEGER", nullable: false),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UserNotification", x => x.Id);
                table.ForeignKey(
                    name: "FK_UserNotification_Identity_Actor",
                    column: x => x.Actor,
                    principalTable: "Identity",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_UserNotification_Identity_Owner",
                    column: x => x.Owner,
                    principalTable: "Identity",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "UserSession",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Owner = table.Column<Guid>(type: "TEXT", nullable: false),
                Scope = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                Key = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                Value = table.Column<string>(type: "TEXT", nullable: true),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UserSession", x => x.Id);
                table.ForeignKey(
                    name: "FK_UserSession_Identity_Owner",
                    column: x => x.Owner,
                    principalTable: "Identity",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Workspace",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Key = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                State = table.Column<int>(type: "INTEGER", nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: true),
                Icon = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                Inherited = table.Column<Guid>(type: "TEXT", nullable: true),
                HomeId = table.Column<Guid>(type: "TEXT", nullable: true),
                Sealed = table.Column<bool>(type: "INTEGER", nullable: false),
                Abstract = table.Column<bool>(type: "INTEGER", nullable: false),
                Owner = table.Column<Guid>(type: "TEXT", nullable: true),
                Creator = table.Column<Guid>(type: "TEXT", nullable: true),
                AccessModifier = table.Column<int>(type: "INTEGER", nullable: false),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Workspace", x => x.Id);
                table.UniqueConstraint("AK_Workspace_Guid", x => x.Guid);
                table.ForeignKey(
                    name: "FK_Workspace_Identity_Creator",
                    column: x => x.Creator,
                    principalTable: "Identity",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_Workspace_Identity_Owner",
                    column: x => x.Owner,
                    principalTable: "Identity",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_Workspace_Workspace_Inherited",
                    column: x => x.Inherited,
                    principalTable: "Workspace",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "WqlHistory",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Owner = table.Column<Guid>(type: "TEXT", nullable: false),
                Subject = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                Query = table.Column<string>(type: "TEXT", maxLength: 2048, nullable: false),
                UseCount = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 1),
                LastUsed = table.Column<DateTime>(type: "TEXT", nullable: false),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_WqlHistory", x => x.Id);
                table.ForeignKey(
                    name: "FK_WqlHistory_Identity_Owner",
                    column: x => x.Owner,
                    principalTable: "Identity",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "DashboardColumn",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                View = table.Column<Guid>(type: "TEXT", nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                Size = table.Column<string>(type: "TEXT", maxLength: 64, nullable: true),
                Color = table.Column<string>(type: "TEXT", maxLength: 32, nullable: true),
                Position = table.Column<int>(type: "INTEGER", nullable: false),
                Key = table.Column<string>(type: "TEXT", maxLength: 64, nullable: true),
                Insight = table.Column<Guid>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DashboardColumn", x => x.Id);
                table.UniqueConstraint("AK_DashboardColumn_Guid", x => x.Guid);
                table.ForeignKey(
                    name: "FK_DashboardColumn_Insight_Insight",
                    column: x => x.Insight,
                    principalTable: "Insight",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "InsightBookmark",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Owner = table.Column<Guid>(type: "TEXT", nullable: false),
                Insight = table.Column<Guid>(type: "TEXT", nullable: false),
                Favorite = table.Column<bool>(type: "INTEGER", nullable: false),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_InsightBookmark", x => x.Id);
                table.ForeignKey(
                    name: "FK_InsightBookmark_Identity_Owner",
                    column: x => x.Owner,
                    principalTable: "Identity",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_InsightBookmark_Insight_Insight",
                    column: x => x.Insight,
                    principalTable: "Insight",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "InsightCategory",
            columns: table => new
            {
                CategoryId = table.Column<int>(type: "INTEGER", nullable: false),
                InsightId = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_InsightCategory", x => new { x.CategoryId, x.InsightId });
                table.ForeignKey(
                    name: "FK_InsightCategory_Category_CategoryId",
                    column: x => x.CategoryId,
                    principalTable: "Category",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_InsightCategory_Insight_InsightId",
                    column: x => x.InsightId,
                    principalTable: "Insight",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "InsightView",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                ViewType = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                Configuration = table.Column<string>(type: "TEXT", nullable: true),
                Color = table.Column<string>(type: "TEXT", maxLength: 7, nullable: true),
                Order = table.Column<int>(type: "INTEGER", nullable: false),
                State = table.Column<int>(type: "INTEGER", nullable: false),
                Insight = table.Column<Guid>(type: "TEXT", nullable: false),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_InsightView", x => x.Id);
                table.ForeignKey(
                    name: "FK_InsightView_Insight_Insight",
                    column: x => x.Insight,
                    principalTable: "Insight",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "SecondFactorRecoveryCode",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                SecondFactor = table.Column<Guid>(type: "TEXT", nullable: false),
                CodeHash = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                Used = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SecondFactorRecoveryCode", x => x.Id);
                table.ForeignKey(
                    name: "FK_SecondFactorRecoveryCode_SecondFactor_SecondFactor",
                    column: x => x.SecondFactor,
                    principalTable: "SecondFactor",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AppointmentCalendarSource",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Workspace = table.Column<Guid>(type: "TEXT", nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                Kind = table.Column<string>(type: "TEXT", maxLength: 16, nullable: false),
                SourceWorkspace = table.Column<Guid>(type: "TEXT", nullable: true),
                Query = table.Column<string>(type: "TEXT", nullable: true),
                Color = table.Column<string>(type: "TEXT", maxLength: 32, nullable: true),
                Enabled = table.Column<bool>(type: "INTEGER", nullable: false),
                Order = table.Column<int>(type: "INTEGER", nullable: false),
                CreatedBy = table.Column<Guid>(type: "TEXT", nullable: true),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AppointmentCalendarSource", x => x.Id);
                table.ForeignKey(
                    name: "FK_AppointmentCalendarSource_Workspace_Workspace",
                    column: x => x.Workspace,
                    principalTable: "Workspace",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AutomationRule",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: true),
                State = table.Column<int>(type: "INTEGER", nullable: false),
                Workspace = table.Column<Guid>(type: "TEXT", nullable: false),
                Classes = table.Column<string>(type: "TEXT", nullable: false),
                Trigger = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                TriggerParameter = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                Condition = table.Column<string>(type: "TEXT", nullable: true),
                Actions = table.Column<string>(type: "TEXT", nullable: true),
                RunAs = table.Column<Guid>(type: "TEXT", nullable: true),
                CreatedBy = table.Column<Guid>(type: "TEXT", nullable: true),
                AccessModifier = table.Column<int>(type: "INTEGER", nullable: false),
                Sealed = table.Column<bool>(type: "INTEGER", nullable: false),
                Inherited = table.Column<Guid>(type: "TEXT", nullable: true),
                NextRun = table.Column<DateTime>(type: "TEXT", nullable: true),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AutomationRule", x => x.Id);
                table.UniqueConstraint("AK_AutomationRule_Guid", x => x.Guid);
                table.ForeignKey(
                    name: "FK_AutomationRule_Workspace_Workspace",
                    column: x => x.Workspace,
                    principalTable: "Workspace",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Class",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: true),
                State = table.Column<int>(type: "INTEGER", nullable: false),
                Icon = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false),
                IsAbstract = table.Column<bool>(type: "INTEGER", nullable: false),
                Inherited = table.Column<Guid>(type: "TEXT", nullable: true),
                IsBlueprint = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false),
                Blueprint = table.Column<Guid>(type: "TEXT", nullable: true),
                Sealed = table.Column<bool>(type: "INTEGER", nullable: false),
                Parent = table.Column<Guid>(type: "TEXT", nullable: true),
                AccessModifier = table.Column<int>(type: "INTEGER", nullable: false),
                PortalVisible = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false),
                Kind = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false, defaultValue: "issue"),
                Renderer = table.Column<string>(type: "TEXT", maxLength: 64, nullable: true),
                Workspace = table.Column<Guid>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Class", x => x.Id);
                table.UniqueConstraint("AK_Class_Guid", x => x.Guid);
                table.ForeignKey(
                    name: "FK_Class_Class_Blueprint",
                    column: x => x.Blueprint,
                    principalTable: "Class",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_Class_Class_Inherited",
                    column: x => x.Inherited,
                    principalTable: "Class",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Class_Class_Parent",
                    column: x => x.Parent,
                    principalTable: "Class",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Class_Workspace_Workspace",
                    column: x => x.Workspace,
                    principalTable: "Workspace",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ObjectView",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: true),
                Kind = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false, defaultValue: "issue"),
                ViewType = table.Column<int>(type: "INTEGER", nullable: false),
                Configuration = table.Column<string>(type: "TEXT", nullable: true),
                Color = table.Column<string>(type: "TEXT", maxLength: 7, nullable: true),
                Order = table.Column<int>(type: "INTEGER", nullable: false),
                State = table.Column<int>(type: "INTEGER", nullable: false),
                Workspace = table.Column<Guid>(type: "TEXT", nullable: false),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ObjectView", x => x.Id);
                table.ForeignKey(
                    name: "FK_ObjectView_Workspace_Workspace",
                    column: x => x.Workspace,
                    principalTable: "Workspace",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "PluginSetting",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Plugin = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                Workspace = table.Column<Guid>(type: "TEXT", nullable: true),
                Name = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                Value = table.Column<string>(type: "TEXT", nullable: true),
                UpdatedBy = table.Column<Guid>(type: "TEXT", nullable: true),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PluginSetting", x => x.Id);
                table.ForeignKey(
                    name: "FK_PluginSetting_Workspace_Workspace",
                    column: x => x.Workspace,
                    principalTable: "Workspace",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Sprint",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                Goal = table.Column<string>(type: "TEXT", nullable: true),
                State = table.Column<int>(type: "INTEGER", nullable: false),
                Start = table.Column<DateTime>(type: "TEXT", nullable: true),
                End = table.Column<DateTime>(type: "TEXT", nullable: true),
                Capacity = table.Column<int>(type: "INTEGER", nullable: false),
                Workspace = table.Column<Guid>(type: "TEXT", nullable: false),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Sprint", x => x.Id);
                table.UniqueConstraint("AK_Sprint_Guid", x => x.Guid);
                table.ForeignKey(
                    name: "FK_Sprint_Workspace_Workspace",
                    column: x => x.Workspace,
                    principalTable: "Workspace",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Webhook",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Workspace = table.Column<Guid>(type: "TEXT", nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                Direction = table.Column<int>(type: "INTEGER", nullable: false),
                Url = table.Column<string>(type: "TEXT", maxLength: 1024, nullable: true),
                Integration = table.Column<string>(type: "TEXT", maxLength: 64, nullable: true),
                Secret = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                State = table.Column<int>(type: "INTEGER", nullable: false),
                LastDelivery = table.Column<DateTime>(type: "TEXT", nullable: true),
                LastResult = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Webhook", x => x.Id);
                table.ForeignKey(
                    name: "FK_Webhook_Workspace_Workspace",
                    column: x => x.Workspace,
                    principalTable: "Workspace",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "WorkspaceBookmark",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Owner = table.Column<Guid>(type: "TEXT", nullable: false),
                Workspace = table.Column<Guid>(type: "TEXT", nullable: false),
                Favorite = table.Column<bool>(type: "INTEGER", nullable: false),
                LastVisited = table.Column<DateTime>(type: "TEXT", nullable: false),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_WorkspaceBookmark", x => x.Id);
                table.ForeignKey(
                    name: "FK_WorkspaceBookmark_Identity_Owner",
                    column: x => x.Owner,
                    principalTable: "Identity",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_WorkspaceBookmark_Workspace_Workspace",
                    column: x => x.Workspace,
                    principalTable: "Workspace",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "WorkspaceCategory",
            columns: table => new
            {
                CategoryId = table.Column<int>(type: "INTEGER", nullable: false),
                WorkspaceId = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_WorkspaceCategory", x => new { x.CategoryId, x.WorkspaceId });
                table.ForeignKey(
                    name: "FK_WorkspaceCategory_Category_CategoryId",
                    column: x => x.CategoryId,
                    principalTable: "Category",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_WorkspaceCategory_Workspace_WorkspaceId",
                    column: x => x.WorkspaceId,
                    principalTable: "Workspace",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "WorkspaceTenant",
            columns: table => new
            {
                TenantId = table.Column<int>(type: "INTEGER", nullable: false),
                WorkspaceId = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_WorkspaceTenant", x => new { x.TenantId, x.WorkspaceId });
                table.ForeignKey(
                    name: "FK_WorkspaceTenant_Tenant_TenantId",
                    column: x => x.TenantId,
                    principalTable: "Tenant",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_WorkspaceTenant_Workspace_WorkspaceId",
                    column: x => x.WorkspaceId,
                    principalTable: "Workspace",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Widget",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                Type = table.Column<string>(type: "TEXT", maxLength: 64, nullable: true),
                Color = table.Column<string>(type: "TEXT", maxLength: 32, nullable: true),
                Params = table.Column<string>(type: "TEXT", nullable: true),
                Position = table.Column<int>(type: "INTEGER", nullable: false),
                Wql = table.Column<string>(type: "TEXT", nullable: true),
                Column = table.Column<Guid>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Widget", x => x.Id);
                table.ForeignKey(
                    name: "FK_Widget_DashboardColumn_Column",
                    column: x => x.Column,
                    principalTable: "DashboardColumn",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AutomationRuleBookmark",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Owner = table.Column<Guid>(type: "TEXT", nullable: false),
                Rule = table.Column<Guid>(type: "TEXT", nullable: false),
                Favorite = table.Column<bool>(type: "INTEGER", nullable: false),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AutomationRuleBookmark", x => x.Id);
                table.ForeignKey(
                    name: "FK_AutomationRuleBookmark_AutomationRule_Rule",
                    column: x => x.Rule,
                    principalTable: "AutomationRule",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_AutomationRuleBookmark_Identity_Owner",
                    column: x => x.Owner,
                    principalTable: "Identity",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ApprovalPolicy",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Workspace = table.Column<Guid>(type: "TEXT", nullable: false),
                Class = table.Column<Guid>(type: "TEXT", nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: true),
                Steps = table.Column<string>(type: "TEXT", maxLength: 8192, nullable: false),
                State = table.Column<int>(type: "INTEGER", nullable: false),
                AccessModifier = table.Column<int>(type: "INTEGER", nullable: false),
                AllowSelfApproval = table.Column<bool>(type: "INTEGER", nullable: false),
                DecisiveFields = table.Column<string>(type: "TEXT", nullable: false),
                RequestStatus = table.Column<Guid>(type: "TEXT", nullable: true),
                ApprovedStatus = table.Column<Guid>(type: "TEXT", nullable: true),
                RejectedStatus = table.Column<Guid>(type: "TEXT", nullable: true),
                CreatedBy = table.Column<Guid>(type: "TEXT", nullable: true),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ApprovalPolicy", x => x.Id);
                table.ForeignKey(
                    name: "FK_ApprovalPolicy_Class_Class",
                    column: x => x.Class,
                    principalTable: "Class",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_ApprovalPolicy_Workspace_Workspace",
                    column: x => x.Workspace,
                    principalTable: "Workspace",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Calendar",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: true),
                TimeZone = table.Column<string>(type: "TEXT", maxLength: 64, nullable: true),
                Region = table.Column<string>(type: "TEXT", maxLength: 16, nullable: true),
                State = table.Column<int>(type: "INTEGER", nullable: false),
                IsDefault = table.Column<bool>(type: "INTEGER", nullable: false),
                Icon = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false),
                Class = table.Column<Guid>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Calendar", x => x.Id);
                table.UniqueConstraint("AK_Calendar_Guid", x => x.Guid);
                table.ForeignKey(
                    name: "FK_Calendar_Class_Class",
                    column: x => x.Class,
                    principalTable: "Class",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ClassAllowedChild",
            columns: table => new
            {
                ChildId = table.Column<int>(type: "INTEGER", nullable: false),
                ClassId = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ClassAllowedChild", x => new { x.ChildId, x.ClassId });
                table.ForeignKey(
                    name: "FK_ClassAllowedChild_Class_ChildId",
                    column: x => x.ChildId,
                    principalTable: "Class",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_ClassAllowedChild_Class_ClassId",
                    column: x => x.ClassId,
                    principalTable: "Class",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Field",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                BlueprintSource = table.Column<Guid>(type: "TEXT", nullable: true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: true),
                HelpText = table.Column<string>(type: "TEXT", nullable: true),
                Placeholder = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                State = table.Column<int>(type: "INTEGER", nullable: false),
                Icon = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false),
                Class = table.Column<Guid>(type: "TEXT", nullable: false),
                FieldType = table.Column<int>(type: "INTEGER", maxLength: 128, nullable: false),
                Cardinality = table.Column<int>(type: "INTEGER", nullable: false),
                CardinalityMin = table.Column<int>(type: "INTEGER", nullable: false),
                CardinalityMax = table.Column<int>(type: "INTEGER", nullable: false),
                CardinalityUnlimited = table.Column<bool>(type: "INTEGER", nullable: false),
                RegexPattern = table.Column<string>(type: "TEXT", nullable: true),
                Wql = table.Column<string>(type: "TEXT", nullable: true),
                Options = table.Column<string>(type: "TEXT", nullable: true),
                OptionParents = table.Column<string>(type: "TEXT", nullable: true),
                ReferenceLevels = table.Column<string>(type: "TEXT", nullable: true),
                WorkflowId = table.Column<Guid>(type: "TEXT", nullable: true),
                DefaultPriorityId = table.Column<Guid>(type: "TEXT", nullable: true),
                SelectedPriorityIds = table.Column<string>(type: "TEXT", nullable: true),
                ValidationRules = table.Column<string>(type: "TEXT", nullable: true),
                DefaultSpec = table.Column<string>(type: "TEXT", nullable: true),
                Required = table.Column<bool>(type: "INTEGER", nullable: false),
                Unique = table.Column<bool>(type: "INTEGER", nullable: false),
                Deprecated = table.Column<bool>(type: "INTEGER", nullable: false),
                AccessModifier = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Field", x => x.Id);
                table.UniqueConstraint("AK_Field_Guid", x => x.Guid);
                table.ForeignKey(
                    name: "FK_Field_Class_Class",
                    column: x => x.Class,
                    principalTable: "Class",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Form",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: true),
                FormType = table.Column<int>(type: "INTEGER", nullable: false),
                State = table.Column<int>(type: "INTEGER", nullable: false),
                Icon = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false),
                Class = table.Column<Guid>(type: "TEXT", nullable: false),
                Version = table.Column<int>(type: "INTEGER", nullable: false),
                PortalTemplate = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Form", x => x.Id);
                table.UniqueConstraint("AK_Form_Guid", x => x.Guid);
                table.ForeignKey(
                    name: "FK_Form_Class_Class",
                    column: x => x.Class,
                    principalTable: "Class",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ImportDefinition",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                WorkspaceId = table.Column<Guid>(type: "TEXT", nullable: false),
                ClassId = table.Column<Guid>(type: "TEXT", nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                SourceType = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                Settings = table.Column<string>(type: "TEXT", nullable: true),
                Mapping = table.Column<string>(type: "TEXT", nullable: true),
                KeyColumn = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                Behavior = table.Column<int>(type: "INTEGER", nullable: false),
                Schedule = table.Column<int>(type: "INTEGER", nullable: false),
                IntervalMinutes = table.Column<int>(type: "INTEGER", nullable: false),
                TimeOfDay = table.Column<string>(type: "TEXT", maxLength: 8, nullable: true),
                Weekday = table.Column<int>(type: "INTEGER", nullable: false),
                Enabled = table.Column<bool>(type: "INTEGER", nullable: false),
                Creator = table.Column<Guid>(type: "TEXT", nullable: true),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false),
                NextRun = table.Column<DateTime>(type: "TEXT", nullable: true),
                LockedUntil = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ImportDefinition", x => x.Id);
                table.UniqueConstraint("AK_ImportDefinition_Guid", x => x.Guid);
                table.ForeignKey(
                    name: "FK_ImportDefinition_Class_ClassId",
                    column: x => x.ClassId,
                    principalTable: "Class",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_ImportDefinition_Identity_Creator",
                    column: x => x.Creator,
                    principalTable: "Identity",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_ImportDefinition_Workspace_WorkspaceId",
                    column: x => x.WorkspaceId,
                    principalTable: "Workspace",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "MailInbox",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Workspace = table.Column<Guid>(type: "TEXT", nullable: false),
                Class = table.Column<Guid>(type: "TEXT", nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                Folder = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                Address = table.Column<string>(type: "TEXT", maxLength: 320, nullable: true),
                Mapping = table.Column<string>(type: "TEXT", nullable: true),
                AcceptUnknown = table.Column<bool>(type: "INTEGER", nullable: false),
                Enabled = table.Column<bool>(type: "INTEGER", nullable: false),
                Owner = table.Column<Guid>(type: "TEXT", nullable: false),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MailInbox", x => x.Id);
                table.ForeignKey(
                    name: "FK_MailInbox_Class_Class",
                    column: x => x.Class,
                    principalTable: "Class",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_MailInbox_Workspace_Workspace",
                    column: x => x.Workspace,
                    principalTable: "Workspace",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Priority",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                BlueprintSource = table.Column<Guid>(type: "TEXT", nullable: true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: true),
                State = table.Column<int>(type: "INTEGER", nullable: false),
                Order = table.Column<int>(type: "INTEGER", nullable: false),
                Icon = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false),
                Class = table.Column<Guid>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Priority", x => x.Id);
                table.ForeignKey(
                    name: "FK_Priority_Class_Class",
                    column: x => x.Class,
                    principalTable: "Class",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "SecurityLevel",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: true),
                State = table.Column<int>(type: "INTEGER", nullable: false),
                Rank = table.Column<int>(type: "INTEGER", nullable: false),
                Icon = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false),
                Class = table.Column<Guid>(type: "TEXT", nullable: false),
                PermittedGroupIds = table.Column<string>(type: "TEXT", nullable: true),
                IsDefault = table.Column<bool>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SecurityLevel", x => x.Id);
                table.UniqueConstraint("AK_SecurityLevel_Guid", x => x.Guid);
                table.ForeignKey(
                    name: "FK_SecurityLevel_Class_Class",
                    column: x => x.Class,
                    principalTable: "Class",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Status",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                BlueprintSource = table.Column<Guid>(type: "TEXT", nullable: true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: true),
                Category = table.Column<Guid>(type: "TEXT", nullable: false),
                State = table.Column<int>(type: "INTEGER", nullable: false),
                Icon = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false),
                Class = table.Column<Guid>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Status", x => x.Id);
                table.UniqueConstraint("AK_Status_Guid", x => x.Guid);
                table.ForeignKey(
                    name: "FK_Status_Class_Class",
                    column: x => x.Class,
                    principalTable: "Class",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Status_StatusCategory_Category",
                    column: x => x.Category,
                    principalTable: "StatusCategory",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Template",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: true),
                Category = table.Column<string>(type: "TEXT", maxLength: 128, nullable: true),
                Icon = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                State = table.Column<int>(type: "INTEGER", nullable: false),
                Presets = table.Column<string>(type: "TEXT", nullable: true),
                ServiceRequest = table.Column<bool>(type: "INTEGER", nullable: false),
                Portals = table.Column<string>(type: "TEXT", nullable: true),
                PortalFields = table.Column<string>(type: "TEXT", nullable: true),
                Class = table.Column<Guid>(type: "TEXT", nullable: false),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Template", x => x.Id);
                table.UniqueConstraint("AK_Template_Guid", x => x.Guid);
                table.ForeignKey(
                    name: "FK_Template_Class_Class",
                    column: x => x.Class,
                    principalTable: "Class",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Workflow",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                BlueprintSource = table.Column<Guid>(type: "TEXT", nullable: true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: true),
                State = table.Column<int>(type: "INTEGER", nullable: false),
                Icon = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false),
                Class = table.Column<Guid>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Workflow", x => x.Id);
                table.UniqueConstraint("AK_Workflow_Guid", x => x.Guid);
                table.ForeignKey(
                    name: "FK_Workflow_Class_Class",
                    column: x => x.Class,
                    principalTable: "Class",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "BusinessHourSlot",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                DayOfWeek = table.Column<int>(type: "INTEGER", nullable: false),
                Enabled = table.Column<bool>(type: "INTEGER", nullable: false),
                StartTime = table.Column<TimeOnly>(type: "TEXT", nullable: false),
                EndTime = table.Column<TimeOnly>(type: "TEXT", nullable: false),
                Calendar = table.Column<Guid>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_BusinessHourSlot", x => x.Id);
                table.ForeignKey(
                    name: "FK_BusinessHourSlot_Calendar_Calendar",
                    column: x => x.Calendar,
                    principalTable: "Calendar",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Holiday",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Date = table.Column<DateOnly>(type: "TEXT", nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                Region = table.Column<string>(type: "TEXT", maxLength: 16, nullable: true),
                Enabled = table.Column<bool>(type: "INTEGER", nullable: false),
                Calendar = table.Column<Guid>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Holiday", x => x.Id);
                table.ForeignKey(
                    name: "FK_Holiday_Calendar_Calendar",
                    column: x => x.Calendar,
                    principalTable: "Calendar",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "SlaPolicy",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: true),
                State = table.Column<int>(type: "INTEGER", nullable: false),
                Priority = table.Column<int>(type: "INTEGER", nullable: false),
                Calendar = table.Column<Guid>(type: "TEXT", nullable: true),
                Notifications = table.Column<int>(type: "INTEGER", nullable: false),
                PauseOn = table.Column<string>(type: "TEXT", nullable: true),
                Icon = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false),
                Class = table.Column<Guid>(type: "TEXT", nullable: false),
                Owner = table.Column<Guid>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SlaPolicy", x => x.Id);
                table.UniqueConstraint("AK_SlaPolicy_Guid", x => x.Guid);
                table.ForeignKey(
                    name: "FK_SlaPolicy_Calendar_Calendar",
                    column: x => x.Calendar,
                    principalTable: "Calendar",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_SlaPolicy_Class_Class",
                    column: x => x.Class,
                    principalTable: "Class",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_SlaPolicy_Identity_Owner",
                    column: x => x.Owner,
                    principalTable: "Identity",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.SetNull);
            });

        migrationBuilder.CreateTable(
            name: "FieldOverride",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                ClassId = table.Column<Guid>(type: "TEXT", nullable: false),
                FieldId = table.Column<Guid>(type: "TEXT", nullable: false),
                Label = table.Column<string>(type: "TEXT", maxLength: 64, nullable: true),
                Required = table.Column<bool>(type: "INTEGER", nullable: true),
                HelpText = table.Column<string>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_FieldOverride", x => x.Id);
                table.ForeignKey(
                    name: "FK_FieldOverride_Class_ClassId",
                    column: x => x.ClassId,
                    principalTable: "Class",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_FieldOverride_Field_FieldId",
                    column: x => x.FieldId,
                    principalTable: "Field",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "FormDraft",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Form = table.Column<Guid>(type: "TEXT", nullable: false),
                Content = table.Column<string>(type: "TEXT", nullable: false),
                Revision = table.Column<int>(type: "INTEGER", nullable: false),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updater = table.Column<Guid>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_FormDraft", x => x.Id);
                table.ForeignKey(
                    name: "FK_FormDraft_Form_Form",
                    column: x => x.Form,
                    principalTable: "Form",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_FormDraft_Identity_Updater",
                    column: x => x.Updater,
                    principalTable: "Identity",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.SetNull);
            });

        migrationBuilder.CreateTable(
            name: "FormTab",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Form = table.Column<Guid>(type: "TEXT", nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                Position = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_FormTab", x => x.Id);
                table.UniqueConstraint("AK_FormTab_Guid", x => x.Guid);
                table.ForeignKey(
                    name: "FK_FormTab_Form_Form",
                    column: x => x.Form,
                    principalTable: "Form",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ImportRun",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                DefinitionId = table.Column<Guid>(type: "TEXT", nullable: false),
                Started = table.Column<DateTime>(type: "TEXT", nullable: false),
                Finished = table.Column<DateTime>(type: "TEXT", nullable: true),
                Status = table.Column<int>(type: "INTEGER", nullable: false),
                Scheduled = table.Column<bool>(type: "INTEGER", nullable: false),
                Read = table.Column<int>(type: "INTEGER", nullable: false),
                CreatedCount = table.Column<int>(type: "INTEGER", nullable: false),
                UpdatedCount = table.Column<int>(type: "INTEGER", nullable: false),
                Unchanged = table.Column<int>(type: "INTEGER", nullable: false),
                Skipped = table.Column<int>(type: "INTEGER", nullable: false),
                Failed = table.Column<int>(type: "INTEGER", nullable: false),
                Log = table.Column<string>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ImportRun", x => x.Id);
                table.ForeignKey(
                    name: "FK_ImportRun_ImportDefinition_DefinitionId",
                    column: x => x.DefinitionId,
                    principalTable: "ImportDefinition",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Object",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Key = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                Summary = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: true),
                State = table.Column<int>(type: "INTEGER", nullable: false),
                Icon = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false),
                Kind = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false, defaultValue: "issue"),
                Workspace = table.Column<Guid>(type: "TEXT", nullable: false),
                Class = table.Column<Guid>(type: "TEXT", nullable: false),
                SecurityLevel = table.Column<Guid>(type: "TEXT", nullable: true),
                PortalRestricted = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false),
                Parent = table.Column<Guid>(type: "TEXT", nullable: true),
                Creator = table.Column<Guid>(type: "TEXT", nullable: true),
                Assignee = table.Column<Guid>(type: "TEXT", nullable: true),
                Updater = table.Column<Guid>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Object", x => x.Id);
                table.UniqueConstraint("AK_Object_Guid", x => x.Guid);
                table.ForeignKey(
                    name: "FK_Object_Class_Class",
                    column: x => x.Class,
                    principalTable: "Class",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Object_Identity_Assignee",
                    column: x => x.Assignee,
                    principalTable: "Identity",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Object_Identity_Creator",
                    column: x => x.Creator,
                    principalTable: "Identity",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Object_Identity_Updater",
                    column: x => x.Updater,
                    principalTable: "Identity",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Object_Object_Parent",
                    column: x => x.Parent,
                    principalTable: "Object",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Object_SecurityLevel_SecurityLevel",
                    column: x => x.SecurityLevel,
                    principalTable: "SecurityLevel",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_Object_Workspace_Workspace",
                    column: x => x.Workspace,
                    principalTable: "Workspace",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "TemplateClass",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Template = table.Column<Guid>(type: "TEXT", nullable: false),
                Class = table.Column<Guid>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TemplateClass", x => x.Id);
                table.ForeignKey(
                    name: "FK_TemplateClass_Class_Class",
                    column: x => x.Class,
                    principalTable: "Class",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_TemplateClass_Template_Template",
                    column: x => x.Template,
                    principalTable: "Template",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "TemplateHierarchy",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: true),
                Category = table.Column<string>(type: "TEXT", maxLength: 128, nullable: true),
                Icon = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                State = table.Column<int>(type: "INTEGER", nullable: false),
                Workspace = table.Column<Guid>(type: "TEXT", nullable: false),
                RootTemplate = table.Column<Guid>(type: "TEXT", nullable: false),
                RootClass = table.Column<Guid>(type: "TEXT", nullable: true),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TemplateHierarchy", x => x.Id);
                table.UniqueConstraint("AK_TemplateHierarchy_Guid", x => x.Guid);
                table.ForeignKey(
                    name: "FK_TemplateHierarchy_Template_RootTemplate",
                    column: x => x.RootTemplate,
                    principalTable: "Template",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_TemplateHierarchy_Workspace_Workspace",
                    column: x => x.Workspace,
                    principalTable: "Workspace",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Transition",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                BlueprintSource = table.Column<Guid>(type: "TEXT", nullable: true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: true),
                State = table.Column<int>(type: "INTEGER", nullable: false),
                Color = table.Column<string>(type: "TEXT", maxLength: 32, nullable: true),
                DashArray = table.Column<string>(type: "TEXT", maxLength: 64, nullable: true),
                Waypoints = table.Column<string>(type: "TEXT", nullable: true),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false),
                Workflow = table.Column<Guid>(type: "TEXT", nullable: false),
                SourceId = table.Column<Guid>(type: "TEXT", nullable: false),
                TargetId = table.Column<Guid>(type: "TEXT", nullable: false),
                GuardExpression = table.Column<string>(type: "TEXT", nullable: true),
                ValidatorExpression = table.Column<string>(type: "TEXT", nullable: true),
                PostFunctions = table.Column<string>(type: "TEXT", nullable: true),
                ScreenForm = table.Column<Guid>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Transition", x => x.Id);
                table.ForeignKey(
                    name: "FK_Transition_Form_ScreenForm",
                    column: x => x.ScreenForm,
                    principalTable: "Form",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_Transition_Status_SourceId",
                    column: x => x.SourceId,
                    principalTable: "Status",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Transition_Status_TargetId",
                    column: x => x.TargetId,
                    principalTable: "Status",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Transition_Workflow_Workflow",
                    column: x => x.Workflow,
                    principalTable: "Workflow",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "WorkflowDraft",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Workflow = table.Column<Guid>(type: "TEXT", nullable: false),
                Content = table.Column<string>(type: "TEXT", nullable: false),
                Revision = table.Column<int>(type: "INTEGER", nullable: false),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updater = table.Column<Guid>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_WorkflowDraft", x => x.Id);
                table.ForeignKey(
                    name: "FK_WorkflowDraft_Identity_Updater",
                    column: x => x.Updater,
                    principalTable: "Identity",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_WorkflowDraft_Workflow_Workflow",
                    column: x => x.Workflow,
                    principalTable: "Workflow",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "WorkflowStatus",
            columns: table => new
            {
                Workflow = table.Column<Guid>(type: "TEXT", nullable: false),
                Status = table.Column<Guid>(type: "TEXT", nullable: false),
                X = table.Column<int>(type: "INTEGER", nullable: false),
                Y = table.Column<int>(type: "INTEGER", nullable: false),
                IsStart = table.Column<bool>(type: "INTEGER", nullable: false),
                IsEnd = table.Column<bool>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_WorkflowStatus", x => new { x.Workflow, x.Status });
                table.ForeignKey(
                    name: "FK_WorkflowStatus_Status_Status",
                    column: x => x.Status,
                    principalTable: "Status",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_WorkflowStatus_Workflow_Workflow",
                    column: x => x.Workflow,
                    principalTable: "Workflow",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "SlaEscalationLevel",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Level = table.Column<int>(type: "INTEGER", nullable: false),
                AfterValue = table.Column<int>(type: "INTEGER", nullable: false),
                Unit = table.Column<int>(type: "INTEGER", nullable: false),
                Notify = table.Column<string>(type: "TEXT", maxLength: 512, nullable: true),
                Policy = table.Column<Guid>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SlaEscalationLevel", x => x.Id);
                table.ForeignKey(
                    name: "FK_SlaEscalationLevel_SlaPolicy_Policy",
                    column: x => x.Policy,
                    principalTable: "SlaPolicy",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "SlaScopeRule",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                RuleType = table.Column<int>(type: "INTEGER", nullable: false),
                Value = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                Policy = table.Column<Guid>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SlaScopeRule", x => x.Id);
                table.ForeignKey(
                    name: "FK_SlaScopeRule_SlaPolicy_Policy",
                    column: x => x.Policy,
                    principalTable: "SlaPolicy",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "SlaTarget",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                Kind = table.Column<int>(type: "INTEGER", nullable: false),
                TargetValue = table.Column<int>(type: "INTEGER", nullable: false),
                Unit = table.Column<int>(type: "INTEGER", nullable: false),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false),
                Policy = table.Column<Guid>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SlaTarget", x => x.Id);
                table.ForeignKey(
                    name: "FK_SlaTarget_SlaPolicy_Policy",
                    column: x => x.Policy,
                    principalTable: "SlaPolicy",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "FormElement",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Tab = table.Column<Guid>(type: "TEXT", nullable: false),
                Parent = table.Column<Guid>(type: "TEXT", nullable: true),
                Position = table.Column<int>(type: "INTEGER", nullable: false),
                Kind = table.Column<int>(type: "INTEGER", nullable: false),
                LabelOverride = table.Column<string>(type: "TEXT", nullable: true),
                RequiredOverride = table.Column<bool>(type: "INTEGER", nullable: true),
                HelpOverride = table.Column<string>(type: "TEXT", nullable: true),
                Field = table.Column<Guid>(type: "TEXT", nullable: true),
                Label = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                Layout = table.Column<int>(type: "INTEGER", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_FormElement", x => x.Id);
                table.UniqueConstraint("AK_FormElement_Guid", x => x.Guid);
                table.ForeignKey(
                    name: "FK_FormElement_Field_Field",
                    column: x => x.Field,
                    principalTable: "Field",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_FormElement_FormElement_Parent",
                    column: x => x.Parent,
                    principalTable: "FormElement",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_FormElement_FormTab_Tab",
                    column: x => x.Tab,
                    principalTable: "FormTab",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Appointment",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Object = table.Column<Guid>(type: "TEXT", nullable: false),
                Start = table.Column<DateTime>(type: "TEXT", nullable: false),
                End = table.Column<DateTime>(type: "TEXT", nullable: false),
                AllDay = table.Column<bool>(type: "INTEGER", nullable: false),
                TimeZone = table.Column<string>(type: "TEXT", maxLength: 64, nullable: true),
                Location = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                Recurrence = table.Column<string>(type: "TEXT", maxLength: 512, nullable: true),
                Exceptions = table.Column<string>(type: "TEXT", nullable: true),
                SeriesEnd = table.Column<DateTime>(type: "TEXT", nullable: true),
                AutoClose = table.Column<bool>(type: "INTEGER", nullable: false),
                Closed = table.Column<DateTime>(type: "TEXT", nullable: true),
                Organizer = table.Column<Guid>(type: "TEXT", nullable: true),
                ExternalId = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Appointment", x => x.Id);
                table.ForeignKey(
                    name: "FK_Appointment_Object_Object",
                    column: x => x.Object,
                    principalTable: "Object",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AppointmentParticipant",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Object = table.Column<Guid>(type: "TEXT", nullable: false),
                Identity = table.Column<Guid>(type: "TEXT", nullable: true),
                Name = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                Email = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                Role = table.Column<int>(type: "INTEGER", nullable: false),
                Response = table.Column<int>(type: "INTEGER", nullable: false),
                Comment = table.Column<string>(type: "TEXT", maxLength: 1024, nullable: true),
                Responded = table.Column<DateTime>(type: "TEXT", nullable: true),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AppointmentParticipant", x => x.Id);
                table.ForeignKey(
                    name: "FK_AppointmentParticipant_Object_Object",
                    column: x => x.Object,
                    principalTable: "Object",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AppointmentResource",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Object = table.Column<Guid>(type: "TEXT", nullable: false),
                Resource = table.Column<Guid>(type: "TEXT", nullable: false),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AppointmentResource", x => x.Id);
                table.ForeignKey(
                    name: "FK_AppointmentResource_Object_Object",
                    column: x => x.Object,
                    principalTable: "Object",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Approval",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Object = table.Column<Guid>(type: "TEXT", nullable: false),
                Policy = table.Column<Guid>(type: "TEXT", nullable: false),
                PolicyName = table.Column<string>(type: "TEXT", maxLength: 128, nullable: true),
                Steps = table.Column<string>(type: "TEXT", nullable: false),
                AllowSelfApproval = table.Column<bool>(type: "INTEGER", nullable: false),
                State = table.Column<int>(type: "INTEGER", nullable: false),
                CurrentStep = table.Column<int>(type: "INTEGER", nullable: false),
                RequestedBy = table.Column<Guid>(type: "TEXT", nullable: false),
                Note = table.Column<string>(type: "TEXT", maxLength: 2048, nullable: true),
                Requested = table.Column<DateTime>(type: "TEXT", nullable: false),
                StepStarted = table.Column<DateTime>(type: "TEXT", nullable: false),
                Completed = table.Column<DateTime>(type: "TEXT", nullable: true),
                Outcome = table.Column<string>(type: "TEXT", maxLength: 1024, nullable: true),
                Version = table.Column<Guid>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Approval", x => x.Id);
                table.UniqueConstraint("AK_Approval_Guid", x => x.Guid);
                table.ForeignKey(
                    name: "FK_Approval_Object_Object",
                    column: x => x.Object,
                    principalTable: "Object",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Attachment",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                FileName = table.Column<string>(type: "TEXT", nullable: false),
                ContentType = table.Column<string>(type: "TEXT", nullable: true),
                Version = table.Column<int>(type: "INTEGER", nullable: false),
                Size = table.Column<long>(type: "INTEGER", nullable: false),
                StoragePath = table.Column<string>(type: "TEXT", nullable: true),
                Content = table.Column<byte[]>(type: "BLOB", nullable: true),
                Description = table.Column<string>(type: "TEXT", nullable: true),
                State = table.Column<int>(type: "INTEGER", nullable: false),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false),
                Object = table.Column<Guid>(type: "TEXT", nullable: false),
                Uploader = table.Column<Guid>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Attachment", x => x.Id);
                table.ForeignKey(
                    name: "FK_Attachment_Identity_Uploader",
                    column: x => x.Uploader,
                    principalTable: "Identity",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Attachment_Object_Object",
                    column: x => x.Object,
                    principalTable: "Object",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Comment",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Content = table.Column<string>(type: "TEXT", nullable: false),
                State = table.Column<int>(type: "INTEGER", nullable: false),
                Visibility = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 0),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false),
                DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                IsPinned = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false),
                Object = table.Column<Guid>(type: "TEXT", nullable: false),
                Author = table.Column<Guid>(type: "TEXT", nullable: false),
                ParentComment = table.Column<Guid>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Comment", x => x.Id);
                table.UniqueConstraint("AK_Comment_Guid", x => x.Guid);
                table.ForeignKey(
                    name: "FK_Comment_Comment_ParentComment",
                    column: x => x.ParentComment,
                    principalTable: "Comment",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Comment_Identity_Author",
                    column: x => x.Author,
                    principalTable: "Identity",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Comment_Object_Object",
                    column: x => x.Object,
                    principalTable: "Object",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ImportLink",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                DefinitionId = table.Column<Guid>(type: "TEXT", nullable: false),
                ExternalKey = table.Column<string>(type: "TEXT", maxLength: 512, nullable: false),
                ObjectId = table.Column<Guid>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ImportLink", x => x.Id);
                table.ForeignKey(
                    name: "FK_ImportLink_ImportDefinition_DefinitionId",
                    column: x => x.DefinitionId,
                    principalTable: "ImportDefinition",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_ImportLink_Object_ObjectId",
                    column: x => x.ObjectId,
                    principalTable: "Object",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ObjectAudienceShare",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Object = table.Column<Guid>(type: "TEXT", nullable: false),
                Group = table.Column<Guid>(type: "TEXT", nullable: true),
                Organization = table.Column<Guid>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ObjectAudienceShare", x => x.Id);
                table.ForeignKey(
                    name: "FK_ObjectAudienceShare_Object_Object",
                    column: x => x.Object,
                    principalTable: "Object",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ObjectDraft",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Object = table.Column<Guid>(type: "TEXT", nullable: false),
                Summary = table.Column<string>(type: "TEXT", nullable: true),
                Description = table.Column<string>(type: "TEXT", nullable: true),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updater = table.Column<Guid>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ObjectDraft", x => x.Id);
                table.ForeignKey(
                    name: "FK_ObjectDraft_Identity_Updater",
                    column: x => x.Updater,
                    principalTable: "Identity",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_ObjectDraft_Object_Object",
                    column: x => x.Object,
                    principalTable: "Object",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ObjectKeyAlias",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Key = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                Object = table.Column<Guid>(type: "TEXT", nullable: false),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ObjectKeyAlias", x => x.Id);
                table.ForeignKey(
                    name: "FK_ObjectKeyAlias_Object_Object",
                    column: x => x.Object,
                    principalTable: "Object",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ObjectPath",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Object = table.Column<Guid>(type: "TEXT", nullable: false),
                Workspace = table.Column<Guid>(type: "TEXT", nullable: false),
                Path = table.Column<string>(type: "TEXT", maxLength: 2048, nullable: false),
                Depth = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ObjectPath", x => x.Id);
                table.ForeignKey(
                    name: "FK_ObjectPath_Object_Object",
                    column: x => x.Object,
                    principalTable: "Object",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ObjectPlanning",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Object = table.Column<Guid>(type: "TEXT", nullable: false),
                Sprint = table.Column<Guid>(type: "TEXT", nullable: true),
                Rank = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 0)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ObjectPlanning", x => x.Id);
                table.ForeignKey(
                    name: "FK_ObjectPlanning_Object_Object",
                    column: x => x.Object,
                    principalTable: "Object",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_ObjectPlanning_Sprint_Sprint",
                    column: x => x.Sprint,
                    principalTable: "Sprint",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.SetNull);
            });

        migrationBuilder.CreateTable(
            name: "ObjectRelation",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                System = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                Type = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                Direction = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                Status = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                Source = table.Column<Guid>(type: "TEXT", nullable: false),
                Target = table.Column<Guid>(type: "TEXT", nullable: true),
                TargetUri = table.Column<string>(type: "TEXT", maxLength: 2048, nullable: true),
                TargetTitle = table.Column<string>(type: "TEXT", maxLength: 512, nullable: true),
                Comment = table.Column<string>(type: "TEXT", nullable: true),
                CreatedBy = table.Column<Guid>(type: "TEXT", nullable: true),
                Metadata = table.Column<string>(type: "TEXT", nullable: true),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ObjectRelation", x => x.Id);
                table.ForeignKey(
                    name: "FK_ObjectRelation_Identity_CreatedBy",
                    column: x => x.CreatedBy,
                    principalTable: "Identity",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_ObjectRelation_Object_Source",
                    column: x => x.Source,
                    principalTable: "Object",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_ObjectRelation_Object_Target",
                    column: x => x.Target,
                    principalTable: "Object",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ObjectServiceRequest",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Object = table.Column<Guid>(type: "TEXT", nullable: false),
                Template = table.Column<Guid>(type: "TEXT", nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ObjectServiceRequest", x => x.Id);
                table.ForeignKey(
                    name: "FK_ObjectServiceRequest_Object_Object",
                    column: x => x.Object,
                    principalTable: "Object",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ObjectShare",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Object = table.Column<Guid>(type: "TEXT", nullable: false),
                Identity = table.Column<Guid>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ObjectShare", x => x.Id);
                table.ForeignKey(
                    name: "FK_ObjectShare_Identity_Identity",
                    column: x => x.Identity,
                    principalTable: "Identity",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ObjectShare_Object_Object",
                    column: x => x.Object,
                    principalTable: "Object",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ObjectTag",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Object = table.Column<Guid>(type: "TEXT", nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                Color = table.Column<string>(type: "TEXT", maxLength: 32, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ObjectTag", x => x.Id);
                table.ForeignKey(
                    name: "FK_ObjectTag_Object_Object",
                    column: x => x.Object,
                    principalTable: "Object",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ObjectVisit",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Owner = table.Column<Guid>(type: "TEXT", nullable: false),
                Object = table.Column<Guid>(type: "TEXT", nullable: false),
                LastVisited = table.Column<DateTime>(type: "TEXT", nullable: false),
                Favorite = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false),
                Liked = table.Column<bool>(type: "INTEGER", nullable: false),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ObjectVisit", x => x.Id);
                table.ForeignKey(
                    name: "FK_ObjectVisit_Identity_Owner",
                    column: x => x.Owner,
                    principalTable: "Identity",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ObjectVisit_Object_Object",
                    column: x => x.Object,
                    principalTable: "Object",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ObjectWatcher",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Object = table.Column<Guid>(type: "TEXT", nullable: false),
                Identity = table.Column<Guid>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ObjectWatcher", x => x.Id);
                table.ForeignKey(
                    name: "FK_ObjectWatcher_Identity_Identity",
                    column: x => x.Identity,
                    principalTable: "Identity",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ObjectWatcher_Object_Object",
                    column: x => x.Object,
                    principalTable: "Object",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Poll",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Object = table.Column<Guid>(type: "TEXT", nullable: false),
                Type = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                MultipleChoice = table.Column<bool>(type: "INTEGER", nullable: false),
                AllowMaybe = table.Column<bool>(type: "INTEGER", nullable: false),
                Anonymous = table.Column<bool>(type: "INTEGER", nullable: false),
                HideResults = table.Column<bool>(type: "INTEGER", nullable: false),
                Deadline = table.Column<DateTime>(type: "TEXT", nullable: true),
                Closed = table.Column<DateTime>(type: "TEXT", nullable: true),
                ClosedBy = table.Column<Guid>(type: "TEXT", nullable: true),
                ChosenOption = table.Column<Guid>(type: "TEXT", nullable: true),
                TimeZone = table.Column<string>(type: "TEXT", maxLength: 64, nullable: true),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Poll", x => x.Id);
                table.ForeignKey(
                    name: "FK_Poll_Object_Object",
                    column: x => x.Object,
                    principalTable: "Object",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "PollOption",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Object = table.Column<Guid>(type: "TEXT", nullable: false),
                Order = table.Column<int>(type: "INTEGER", nullable: false),
                Text = table.Column<string>(type: "TEXT", maxLength: 512, nullable: true),
                Start = table.Column<DateTime>(type: "TEXT", nullable: true),
                End = table.Column<DateTime>(type: "TEXT", nullable: true),
                AllDay = table.Column<bool>(type: "INTEGER", nullable: false),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PollOption", x => x.Id);
                table.UniqueConstraint("AK_PollOption_Guid", x => x.Guid);
                table.ForeignKey(
                    name: "FK_PollOption_Object_Object",
                    column: x => x.Object,
                    principalTable: "Object",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Value",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Object = table.Column<Guid>(type: "TEXT", nullable: false),
                Field = table.Column<Guid>(type: "TEXT", nullable: false),
                Data = table.Column<string>(type: "TEXT", nullable: true),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Value", x => x.Id);
                table.ForeignKey(
                    name: "FK_Value_Field_Field",
                    column: x => x.Field,
                    principalTable: "Field",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Value_Object_Object",
                    column: x => x.Object,
                    principalTable: "Object",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "TemplateHierarchyNode",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Hierarchy = table.Column<Guid>(type: "TEXT", nullable: false),
                ParentNode = table.Column<Guid>(type: "TEXT", nullable: true),
                Template = table.Column<Guid>(type: "TEXT", nullable: false),
                Class = table.Column<Guid>(type: "TEXT", nullable: true),
                Order = table.Column<int>(type: "INTEGER", nullable: false),
                AsChild = table.Column<bool>(type: "INTEGER", nullable: false),
                Assignee = table.Column<Guid>(type: "TEXT", nullable: true),
                Links = table.Column<string>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TemplateHierarchyNode", x => x.Id);
                table.ForeignKey(
                    name: "FK_TemplateHierarchyNode_Identity_Assignee",
                    column: x => x.Assignee,
                    principalTable: "Identity",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_TemplateHierarchyNode_TemplateHierarchy_Hierarchy",
                    column: x => x.Hierarchy,
                    principalTable: "TemplateHierarchy",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_TemplateHierarchyNode_Template_Template",
                    column: x => x.Template,
                    principalTable: "Template",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ApprovalDecision",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Approval = table.Column<Guid>(type: "TEXT", nullable: false),
                Step = table.Column<int>(type: "INTEGER", nullable: false),
                Identity = table.Column<Guid>(type: "TEXT", nullable: false),
                Verdict = table.Column<int>(type: "INTEGER", nullable: false),
                Reason = table.Column<string>(type: "TEXT", maxLength: 2048, nullable: true),
                Decided = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ApprovalDecision", x => x.Id);
                table.ForeignKey(
                    name: "FK_ApprovalDecision_Approval_Approval",
                    column: x => x.Approval,
                    principalTable: "Approval",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "CommentLike",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Comment = table.Column<Guid>(type: "TEXT", nullable: false),
                Author = table.Column<Guid>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CommentLike", x => x.Id);
                table.ForeignKey(
                    name: "FK_CommentLike_Comment_Comment",
                    column: x => x.Comment,
                    principalTable: "Comment",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CommentLike_Identity_Author",
                    column: x => x.Author,
                    principalTable: "Identity",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "CommentReaction",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Emoji = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Comment = table.Column<Guid>(type: "TEXT", nullable: false),
                Author = table.Column<Guid>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CommentReaction", x => x.Id);
                table.ForeignKey(
                    name: "FK_CommentReaction_Comment_Comment",
                    column: x => x.Comment,
                    principalTable: "Comment",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CommentReaction_Identity_Author",
                    column: x => x.Author,
                    principalTable: "Identity",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "PollVote",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Guid = table.Column<Guid>(type: "TEXT", maxLength: 36, nullable: false),
                Object = table.Column<Guid>(type: "TEXT", nullable: false),
                Option = table.Column<Guid>(type: "TEXT", nullable: false),
                Identity = table.Column<Guid>(type: "TEXT", nullable: false),
                Answer = table.Column<int>(type: "INTEGER", nullable: false),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PollVote", x => x.Id);
                table.ForeignKey(
                    name: "FK_PollVote_PollOption_Option",
                    column: x => x.Option,
                    principalTable: "PollOption",
                    principalColumn: "Guid",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_AccessToken_Owner",
            table: "AccessToken",
            column: "Owner");

        migrationBuilder.CreateIndex(
            name: "IX_AccessToken_TokenId",
            table: "AccessToken",
            column: "TokenId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Appointment_ExternalId",
            table: "Appointment",
            column: "ExternalId");

        migrationBuilder.CreateIndex(
            name: "IX_Appointment_Object",
            table: "Appointment",
            column: "Object",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Appointment_Start_SeriesEnd",
            table: "Appointment",
            columns: new[] { "Start", "SeriesEnd" });

        migrationBuilder.CreateIndex(
            name: "IX_AppointmentCalendarSource_Workspace",
            table: "AppointmentCalendarSource",
            column: "Workspace");

        migrationBuilder.CreateIndex(
            name: "IX_AppointmentParticipant_Identity",
            table: "AppointmentParticipant",
            column: "Identity");

        migrationBuilder.CreateIndex(
            name: "IX_AppointmentParticipant_Object",
            table: "AppointmentParticipant",
            column: "Object");

        migrationBuilder.CreateIndex(
            name: "IX_AppointmentResource_Object_Resource",
            table: "AppointmentResource",
            columns: new[] { "Object", "Resource" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_AppointmentResource_Resource",
            table: "AppointmentResource",
            column: "Resource");

        migrationBuilder.CreateIndex(
            name: "IX_Approval_Guid",
            table: "Approval",
            column: "Guid",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Approval_Object_State",
            table: "Approval",
            columns: new[] { "Object", "State" });

        migrationBuilder.CreateIndex(
            name: "IX_Approval_State",
            table: "Approval",
            column: "State");

        migrationBuilder.CreateIndex(
            name: "IX_ApprovalDecision_Approval_Step_Identity",
            table: "ApprovalDecision",
            columns: new[] { "Approval", "Step", "Identity" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ApprovalPolicy_Class",
            table: "ApprovalPolicy",
            column: "Class");

        migrationBuilder.CreateIndex(
            name: "IX_ApprovalPolicy_Workspace_Name",
            table: "ApprovalPolicy",
            columns: new[] { "Workspace", "Name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Attachment_Object_Created",
            table: "Attachment",
            columns: new[] { "Object", "Created" });

        migrationBuilder.CreateIndex(
            name: "IX_Attachment_Object_FileName_Version",
            table: "Attachment",
            columns: new[] { "Object", "FileName", "Version" });

        migrationBuilder.CreateIndex(
            name: "IX_Attachment_Uploader",
            table: "Attachment",
            column: "Uploader");

        migrationBuilder.CreateIndex(
            name: "IX_AuditDelta_Attribute",
            table: "AuditDelta",
            column: "Attribute");

        migrationBuilder.CreateIndex(
            name: "IX_AuditDelta_Event_Ordinal",
            table: "AuditDelta",
            columns: new[] { "Event", "Ordinal" });

        migrationBuilder.CreateIndex(
            name: "IX_AuditEvent_Category_Timestamp",
            table: "AuditEvent",
            columns: new[] { "Category", "Timestamp" });

        migrationBuilder.CreateIndex(
            name: "IX_AuditEvent_Correlation",
            table: "AuditEvent",
            column: "Correlation");

        migrationBuilder.CreateIndex(
            name: "IX_AuditEvent_Origin_Timestamp",
            table: "AuditEvent",
            columns: new[] { "Origin", "Timestamp" });

        migrationBuilder.CreateIndex(
            name: "IX_AuditEvent_Sequence",
            table: "AuditEvent",
            column: "Sequence",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_AuditEvent_TargetType_Target_Sequence",
            table: "AuditEvent",
            columns: new[] { "TargetType", "Target", "Sequence" });

        migrationBuilder.CreateIndex(
            name: "IX_AuditEvent_Timestamp",
            table: "AuditEvent",
            column: "Timestamp");

        migrationBuilder.CreateIndex(
            name: "IX_AutomationJob_Deduplication",
            table: "AutomationJob",
            column: "Deduplication",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_AutomationJob_Rule",
            table: "AutomationJob",
            column: "Rule");

        migrationBuilder.CreateIndex(
            name: "IX_AutomationJob_State_NextAttempt",
            table: "AutomationJob",
            columns: new[] { "State", "NextAttempt" });

        migrationBuilder.CreateIndex(
            name: "IX_AutomationJob_Workspace",
            table: "AutomationJob",
            column: "Workspace");

        migrationBuilder.CreateIndex(
            name: "IX_AutomationJobStep_Job",
            table: "AutomationJobStep",
            column: "Job");

        migrationBuilder.CreateIndex(
            name: "IX_AutomationRule_Workspace_Trigger",
            table: "AutomationRule",
            columns: new[] { "Workspace", "Trigger" });

        migrationBuilder.CreateIndex(
            name: "IX_AutomationRuleBookmark_Owner_Rule",
            table: "AutomationRuleBookmark",
            columns: new[] { "Owner", "Rule" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_AutomationRuleBookmark_Rule",
            table: "AutomationRuleBookmark",
            column: "Rule");

        migrationBuilder.CreateIndex(
            name: "IX_Branding_Guid",
            table: "Branding",
            column: "Guid",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_BusinessHourSlot_Calendar_DayOfWeek",
            table: "BusinessHourSlot",
            columns: new[] { "Calendar", "DayOfWeek" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Calendar_Class_Name",
            table: "Calendar",
            columns: new[] { "Class", "Name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Category_Name",
            table: "Category",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Change_Commit_Ordinal",
            table: "Change",
            columns: new[] { "Commit", "Ordinal" });

        migrationBuilder.CreateIndex(
            name: "IX_Change_Field_Name",
            table: "Change",
            columns: new[] { "Field", "Name" });

        migrationBuilder.CreateIndex(
            name: "IX_Class_Blueprint",
            table: "Class",
            column: "Blueprint");

        migrationBuilder.CreateIndex(
            name: "IX_Class_Inherited",
            table: "Class",
            column: "Inherited");

        migrationBuilder.CreateIndex(
            name: "IX_Class_Parent",
            table: "Class",
            column: "Parent");

        migrationBuilder.CreateIndex(
            name: "IX_Class_Workspace_Name",
            table: "Class",
            columns: new[] { "Workspace", "Name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ClassAllowedChild_ClassId",
            table: "ClassAllowedChild",
            column: "ClassId");

        migrationBuilder.CreateIndex(
            name: "IX_Comment_Author",
            table: "Comment",
            column: "Author");

        migrationBuilder.CreateIndex(
            name: "IX_Comment_Object_Created",
            table: "Comment",
            columns: new[] { "Object", "Created" });

        migrationBuilder.CreateIndex(
            name: "IX_Comment_ParentComment",
            table: "Comment",
            column: "ParentComment");

        migrationBuilder.CreateIndex(
            name: "IX_CommentLike_Author",
            table: "CommentLike",
            column: "Author");

        migrationBuilder.CreateIndex(
            name: "IX_CommentLike_Comment_Author",
            table: "CommentLike",
            columns: new[] { "Comment", "Author" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_CommentReaction_Author",
            table: "CommentReaction",
            column: "Author");

        migrationBuilder.CreateIndex(
            name: "IX_CommentReaction_Comment_Author_Emoji",
            table: "CommentReaction",
            columns: new[] { "Comment", "Author", "Emoji" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Commit_Object_Created",
            table: "Commit",
            columns: new[] { "Object", "Created" });

        migrationBuilder.CreateIndex(
            name: "IX_Commit_Object_Number",
            table: "Commit",
            columns: new[] { "Object", "Number" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_CustomQuickfilter_Guid",
            table: "CustomQuickfilter",
            column: "Guid",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_CustomQuickfilter_Owner",
            table: "CustomQuickfilter",
            column: "Owner");

        migrationBuilder.CreateIndex(
            name: "IX_CustomQuickfilter_ViewKey_ContextKey",
            table: "CustomQuickfilter",
            columns: new[] { "ViewKey", "ContextKey" });

        migrationBuilder.CreateIndex(
            name: "IX_DashboardColumn_Insight",
            table: "DashboardColumn",
            column: "Insight");

        migrationBuilder.CreateIndex(
            name: "IX_Field_Class_Name",
            table: "Field",
            columns: new[] { "Class", "Name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_FieldOverride_ClassId_FieldId",
            table: "FieldOverride",
            columns: new[] { "ClassId", "FieldId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_FieldOverride_FieldId",
            table: "FieldOverride",
            column: "FieldId");

        migrationBuilder.CreateIndex(
            name: "IX_Form_Class_Name",
            table: "Form",
            columns: new[] { "Class", "Name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_FormDraft_Form",
            table: "FormDraft",
            column: "Form",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_FormDraft_Updater",
            table: "FormDraft",
            column: "Updater");

        migrationBuilder.CreateIndex(
            name: "IX_FormElement_Field",
            table: "FormElement",
            column: "Field");

        migrationBuilder.CreateIndex(
            name: "IX_FormElement_Parent",
            table: "FormElement",
            column: "Parent");

        migrationBuilder.CreateIndex(
            name: "IX_FormElement_Tab_Position",
            table: "FormElement",
            columns: new[] { "Tab", "Position" });

        migrationBuilder.CreateIndex(
            name: "IX_FormTab_Form_Position",
            table: "FormTab",
            columns: new[] { "Form", "Position" });

        migrationBuilder.CreateIndex(
            name: "IX_Group_Name",
            table: "Group",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_GroupPolicy_GroupId",
            table: "GroupPolicy",
            column: "GroupId");

        migrationBuilder.CreateIndex(
            name: "IX_HierarchyPath_Guid",
            table: "HierarchyPath",
            column: "Guid",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_HierarchyPath_Owner",
            table: "HierarchyPath",
            column: "Owner");

        migrationBuilder.CreateIndex(
            name: "IX_HierarchyPath_ViewKey_ContextKey",
            table: "HierarchyPath",
            columns: new[] { "ViewKey", "ContextKey" });

        migrationBuilder.CreateIndex(
            name: "IX_Holiday_Calendar_Date",
            table: "Holiday",
            columns: new[] { "Calendar", "Date" });

        migrationBuilder.CreateIndex(
            name: "IX_Identity_AuthenticationSource_ExternalSubject",
            table: "Identity",
            columns: new[] { "AuthenticationSource", "ExternalSubject" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Identity_Deputy",
            table: "Identity",
            column: "Deputy");

        migrationBuilder.CreateIndex(
            name: "IX_Identity_Tenant",
            table: "Identity",
            column: "Tenant");

        migrationBuilder.CreateIndex(
            name: "IX_Identity_UserName",
            table: "Identity",
            column: "UserName");

        migrationBuilder.CreateIndex(
            name: "IX_IdentityGroupMembership_GroupId",
            table: "IdentityGroupMembership",
            column: "GroupId");

        migrationBuilder.CreateIndex(
            name: "IX_IdentitySession_Grant",
            table: "IdentitySession",
            column: "Grant",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_IdentitySession_Owner",
            table: "IdentitySession",
            column: "Owner");

        migrationBuilder.CreateIndex(
            name: "IX_ImportDefinition_ClassId",
            table: "ImportDefinition",
            column: "ClassId");

        migrationBuilder.CreateIndex(
            name: "IX_ImportDefinition_Creator",
            table: "ImportDefinition",
            column: "Creator");

        migrationBuilder.CreateIndex(
            name: "IX_ImportDefinition_Guid",
            table: "ImportDefinition",
            column: "Guid",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ImportDefinition_WorkspaceId",
            table: "ImportDefinition",
            column: "WorkspaceId");

        migrationBuilder.CreateIndex(
            name: "IX_ImportLink_DefinitionId_ExternalKey",
            table: "ImportLink",
            columns: new[] { "DefinitionId", "ExternalKey" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ImportLink_Guid",
            table: "ImportLink",
            column: "Guid",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ImportLink_ObjectId",
            table: "ImportLink",
            column: "ObjectId");

        migrationBuilder.CreateIndex(
            name: "IX_ImportRun_DefinitionId_Started",
            table: "ImportRun",
            columns: new[] { "DefinitionId", "Started" });

        migrationBuilder.CreateIndex(
            name: "IX_ImportRun_Guid",
            table: "ImportRun",
            column: "Guid",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_InboundMail_Guid",
            table: "InboundMail",
            column: "Guid",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_InboundMail_MessageId",
            table: "InboundMail",
            column: "MessageId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_InboundMail_Sender_Received",
            table: "InboundMail",
            columns: new[] { "Sender", "Received" });

        migrationBuilder.CreateIndex(
            name: "IX_InboundMail_State_NextAttempt",
            table: "InboundMail",
            columns: new[] { "State", "NextAttempt" });

        migrationBuilder.CreateIndex(
            name: "IX_Insight_Creator",
            table: "Insight",
            column: "Creator");

        migrationBuilder.CreateIndex(
            name: "IX_Insight_Name",
            table: "Insight",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_InsightBookmark_Insight",
            table: "InsightBookmark",
            column: "Insight");

        migrationBuilder.CreateIndex(
            name: "IX_InsightBookmark_Owner_Insight",
            table: "InsightBookmark",
            columns: new[] { "Owner", "Insight" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_InsightCategory_InsightId",
            table: "InsightCategory",
            column: "InsightId");

        migrationBuilder.CreateIndex(
            name: "IX_InsightView_Guid",
            table: "InsightView",
            column: "Guid",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_InsightView_Insight_Name",
            table: "InsightView",
            columns: new[] { "Insight", "Name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_IssuedObjectKey_Key",
            table: "IssuedObjectKey",
            column: "Key",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_KanbanBoard_Workspace_Kind_View",
            table: "KanbanBoard",
            columns: new[] { "Workspace", "Kind", "View" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_KanbanBoardColumn_Board",
            table: "KanbanBoardColumn",
            column: "Board");

        migrationBuilder.CreateIndex(
            name: "IX_KanbanBoardSwimlane_Board",
            table: "KanbanBoardSwimlane",
            column: "Board");

        migrationBuilder.CreateIndex(
            name: "IX_KindDashboard_Workspace_Kind_View",
            table: "KindDashboard",
            columns: new[] { "Workspace", "Kind", "View" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_KindDashboardColumn_Board",
            table: "KindDashboardColumn",
            column: "Board");

        migrationBuilder.CreateIndex(
            name: "IX_KindDashboardWidget_Column",
            table: "KindDashboardWidget",
            column: "Column");

        migrationBuilder.CreateIndex(
            name: "IX_MailInbox_Class",
            table: "MailInbox",
            column: "Class");

        migrationBuilder.CreateIndex(
            name: "IX_MailInbox_Guid",
            table: "MailInbox",
            column: "Guid",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_MailInbox_Workspace_Name",
            table: "MailInbox",
            columns: new[] { "Workspace", "Name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_MailMessage_Guid",
            table: "MailMessage",
            column: "Guid",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_MailMessage_Key",
            table: "MailMessage",
            column: "Key",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_MailMessage_State_NextAttempt",
            table: "MailMessage",
            columns: new[] { "State", "NextAttempt" });

        migrationBuilder.CreateIndex(
            name: "IX_Maintenance_Guid",
            table: "Maintenance",
            column: "Guid",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_McpConfirmation_Expires",
            table: "McpConfirmation",
            column: "Expires");

        migrationBuilder.CreateIndex(
            name: "IX_McpConfirmation_Guid",
            table: "McpConfirmation",
            column: "Guid",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_NavigatorLink_Name",
            table: "NavigatorLink",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Object_Assignee",
            table: "Object",
            column: "Assignee");

        migrationBuilder.CreateIndex(
            name: "IX_Object_Class",
            table: "Object",
            column: "Class");

        migrationBuilder.CreateIndex(
            name: "IX_Object_Creator",
            table: "Object",
            column: "Creator");

        migrationBuilder.CreateIndex(
            name: "IX_Object_Key",
            table: "Object",
            column: "Key",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Object_Parent",
            table: "Object",
            column: "Parent");

        migrationBuilder.CreateIndex(
            name: "IX_Object_SecurityLevel",
            table: "Object",
            column: "SecurityLevel");

        migrationBuilder.CreateIndex(
            name: "IX_Object_Updater",
            table: "Object",
            column: "Updater");

        migrationBuilder.CreateIndex(
            name: "IX_Object_Workspace_Kind",
            table: "Object",
            columns: new[] { "Workspace", "Kind" });

        migrationBuilder.CreateIndex(
            name: "IX_ObjectAudienceShare_Object",
            table: "ObjectAudienceShare",
            column: "Object");

        migrationBuilder.CreateIndex(
            name: "IX_ObjectCreation_Key",
            table: "ObjectCreation",
            column: "Key",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ObjectDraft_Object",
            table: "ObjectDraft",
            column: "Object",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ObjectDraft_Updater",
            table: "ObjectDraft",
            column: "Updater");

        migrationBuilder.CreateIndex(
            name: "IX_ObjectKeyAlias_Key",
            table: "ObjectKeyAlias",
            column: "Key",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ObjectKeyAlias_Object",
            table: "ObjectKeyAlias",
            column: "Object");

        migrationBuilder.CreateIndex(
            name: "IX_ObjectOperation_Key",
            table: "ObjectOperation",
            column: "Key",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ObjectOperation_Root_Kind",
            table: "ObjectOperation",
            columns: new[] { "Root", "Kind" });

        migrationBuilder.CreateIndex(
            name: "IX_ObjectOperation_State",
            table: "ObjectOperation",
            column: "State");

        migrationBuilder.CreateIndex(
            name: "IX_ObjectOperationItem_Operation_Object",
            table: "ObjectOperationItem",
            columns: new[] { "Operation", "Object" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ObjectPath_Object",
            table: "ObjectPath",
            column: "Object",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ObjectPath_Workspace_Path",
            table: "ObjectPath",
            columns: new[] { "Workspace", "Path" });

        migrationBuilder.CreateIndex(
            name: "IX_ObjectPlanning_Object",
            table: "ObjectPlanning",
            column: "Object",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ObjectPlanning_Sprint",
            table: "ObjectPlanning",
            column: "Sprint");

        migrationBuilder.CreateIndex(
            name: "IX_ObjectRelation_CreatedBy",
            table: "ObjectRelation",
            column: "CreatedBy");

        migrationBuilder.CreateIndex(
            name: "IX_ObjectRelation_Source",
            table: "ObjectRelation",
            column: "Source");

        migrationBuilder.CreateIndex(
            name: "IX_ObjectRelation_Source_Target_Type",
            table: "ObjectRelation",
            columns: new[] { "Source", "Target", "Type" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ObjectRelation_Target",
            table: "ObjectRelation",
            column: "Target");

        migrationBuilder.CreateIndex(
            name: "IX_ObjectRelationType_Key",
            table: "ObjectRelationType",
            column: "Key",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ObjectServiceRequest_Object",
            table: "ObjectServiceRequest",
            column: "Object",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ObjectShare_Identity",
            table: "ObjectShare",
            column: "Identity");

        migrationBuilder.CreateIndex(
            name: "IX_ObjectShare_Object_Identity",
            table: "ObjectShare",
            columns: new[] { "Object", "Identity" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ObjectTag_Object_Name",
            table: "ObjectTag",
            columns: new[] { "Object", "Name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ObjectView_Workspace_Kind_Name",
            table: "ObjectView",
            columns: new[] { "Workspace", "Kind", "Name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ObjectVisit_Object",
            table: "ObjectVisit",
            column: "Object");

        migrationBuilder.CreateIndex(
            name: "IX_ObjectVisit_Owner_Object",
            table: "ObjectVisit",
            columns: new[] { "Owner", "Object" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ObjectWatcher_Identity",
            table: "ObjectWatcher",
            column: "Identity");

        migrationBuilder.CreateIndex(
            name: "IX_ObjectWatcher_Object_Identity",
            table: "ObjectWatcher",
            columns: new[] { "Object", "Identity" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Organization_Guid",
            table: "Organization",
            column: "Guid",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PasswordReset_Identity",
            table: "PasswordReset",
            column: "Identity");

        migrationBuilder.CreateIndex(
            name: "IX_PasswordReset_TokenHash",
            table: "PasswordReset",
            column: "TokenHash",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PermissionAssignment_Group",
            table: "PermissionAssignment",
            column: "Group");

        migrationBuilder.CreateIndex(
            name: "IX_PermissionAssignment_Guid",
            table: "PermissionAssignment",
            column: "Guid",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PermissionAssignment_Identity",
            table: "PermissionAssignment",
            column: "Identity");

        migrationBuilder.CreateIndex(
            name: "IX_PermissionAssignment_Organization",
            table: "PermissionAssignment",
            column: "Organization");

        migrationBuilder.CreateIndex(
            name: "IX_PermissionAssignment_Scope_ScopeId",
            table: "PermissionAssignment",
            columns: new[] { "Scope", "ScopeId" });

        migrationBuilder.CreateIndex(
            name: "IX_PermissionAssignment_Scope_ScopeId_Group_Policy",
            table: "PermissionAssignment",
            columns: new[] { "Scope", "ScopeId", "Group", "Policy" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PermissionAssignment_Scope_ScopeId_Identity_Policy",
            table: "PermissionAssignment",
            columns: new[] { "Scope", "ScopeId", "Identity", "Policy" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PermissionAssignment_Scope_ScopeId_Organization_Policy",
            table: "PermissionAssignment",
            columns: new[] { "Scope", "ScopeId", "Organization", "Policy" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PluginSetting_Guid",
            table: "PluginSetting",
            column: "Guid",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PluginSetting_Plugin_Workspace_Name",
            table: "PluginSetting",
            columns: new[] { "Plugin", "Workspace", "Name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PluginSetting_Workspace",
            table: "PluginSetting",
            column: "Workspace");

        migrationBuilder.CreateIndex(
            name: "IX_Poll_Closed_Deadline",
            table: "Poll",
            columns: new[] { "Closed", "Deadline" });

        migrationBuilder.CreateIndex(
            name: "IX_Poll_Object",
            table: "Poll",
            column: "Object",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PollOption_Object_Order",
            table: "PollOption",
            columns: new[] { "Object", "Order" });

        migrationBuilder.CreateIndex(
            name: "IX_PollVote_Object_Identity",
            table: "PollVote",
            columns: new[] { "Object", "Identity" });

        migrationBuilder.CreateIndex(
            name: "IX_PollVote_Option_Identity",
            table: "PollVote",
            columns: new[] { "Option", "Identity" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Priority_Class_Name",
            table: "Priority",
            columns: new[] { "Class", "Name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_SavedSearch_Owner",
            table: "SavedSearch",
            column: "Owner");

        migrationBuilder.CreateIndex(
            name: "IX_ScimLink_Connection_ExternalId",
            table: "ScimLink",
            columns: new[] { "Connection", "ExternalId" });

        migrationBuilder.CreateIndex(
            name: "IX_ScimLink_Group",
            table: "ScimLink",
            column: "Group",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ScimLink_Identity",
            table: "ScimLink",
            column: "Identity",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_SecondFactor_Guid",
            table: "SecondFactor",
            column: "Guid",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_SecondFactor_Identity",
            table: "SecondFactor",
            column: "Identity",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_SecondFactorRecoveryCode_SecondFactor",
            table: "SecondFactorRecoveryCode",
            column: "SecondFactor");

        migrationBuilder.CreateIndex(
            name: "IX_SecurityLevel_Class_Name",
            table: "SecurityLevel",
            columns: new[] { "Class", "Name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ServicePortal_Guid",
            table: "ServicePortal",
            column: "Guid",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ServicePortal_Key",
            table: "ServicePortal",
            column: "Key",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_SignInPolicy_Guid",
            table: "SignInPolicy",
            column: "Guid",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_SlaEscalationLevel_Policy_Level",
            table: "SlaEscalationLevel",
            columns: new[] { "Policy", "Level" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_SlaPolicy_Calendar",
            table: "SlaPolicy",
            column: "Calendar");

        migrationBuilder.CreateIndex(
            name: "IX_SlaPolicy_Class_Name",
            table: "SlaPolicy",
            columns: new[] { "Class", "Name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_SlaPolicy_Owner",
            table: "SlaPolicy",
            column: "Owner");

        migrationBuilder.CreateIndex(
            name: "IX_SlaScopeRule_Policy",
            table: "SlaScopeRule",
            column: "Policy");

        migrationBuilder.CreateIndex(
            name: "IX_SlaTarget_Policy_Kind",
            table: "SlaTarget",
            columns: new[] { "Policy", "Kind" });

        migrationBuilder.CreateIndex(
            name: "IX_Sprint_Workspace_Name",
            table: "Sprint",
            columns: new[] { "Workspace", "Name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Status_Category_Name_Class",
            table: "Status",
            columns: new[] { "Category", "Name", "Class" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Status_Class_Name",
            table: "Status",
            columns: new[] { "Class", "Name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Template_Class_Name",
            table: "Template",
            columns: new[] { "Class", "Name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_TemplateClass_Class",
            table: "TemplateClass",
            column: "Class");

        migrationBuilder.CreateIndex(
            name: "IX_TemplateClass_Template_Class",
            table: "TemplateClass",
            columns: new[] { "Template", "Class" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_TemplateHierarchy_RootTemplate",
            table: "TemplateHierarchy",
            column: "RootTemplate");

        migrationBuilder.CreateIndex(
            name: "IX_TemplateHierarchy_Workspace_Name",
            table: "TemplateHierarchy",
            columns: new[] { "Workspace", "Name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_TemplateHierarchyNode_Assignee",
            table: "TemplateHierarchyNode",
            column: "Assignee");

        migrationBuilder.CreateIndex(
            name: "IX_TemplateHierarchyNode_Hierarchy",
            table: "TemplateHierarchyNode",
            column: "Hierarchy");

        migrationBuilder.CreateIndex(
            name: "IX_TemplateHierarchyNode_Template",
            table: "TemplateHierarchyNode",
            column: "Template");

        migrationBuilder.CreateIndex(
            name: "IX_Tenant_Name",
            table: "Tenant",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Transition_ScreenForm",
            table: "Transition",
            column: "ScreenForm");

        migrationBuilder.CreateIndex(
            name: "IX_Transition_SourceId",
            table: "Transition",
            column: "SourceId");

        migrationBuilder.CreateIndex(
            name: "IX_Transition_TargetId",
            table: "Transition",
            column: "TargetId");

        migrationBuilder.CreateIndex(
            name: "IX_Transition_Workflow_Name",
            table: "Transition",
            columns: new[] { "Workflow", "Name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_UserNotification_Actor",
            table: "UserNotification",
            column: "Actor");

        migrationBuilder.CreateIndex(
            name: "IX_UserNotification_Owner_Read",
            table: "UserNotification",
            columns: new[] { "Owner", "Read" });

        migrationBuilder.CreateIndex(
            name: "IX_UserSession_Owner_Scope_Key",
            table: "UserSession",
            columns: new[] { "Owner", "Scope", "Key" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Value_Field",
            table: "Value",
            column: "Field");

        migrationBuilder.CreateIndex(
            name: "IX_Value_Object_Field",
            table: "Value",
            columns: new[] { "Object", "Field" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Webhook_Workspace_Name",
            table: "Webhook",
            columns: new[] { "Workspace", "Name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Widget_Column",
            table: "Widget",
            column: "Column");

        migrationBuilder.CreateIndex(
            name: "IX_Workflow_Class_Name",
            table: "Workflow",
            columns: new[] { "Class", "Name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_WorkflowDraft_Updater",
            table: "WorkflowDraft",
            column: "Updater");

        migrationBuilder.CreateIndex(
            name: "IX_WorkflowDraft_Workflow",
            table: "WorkflowDraft",
            column: "Workflow",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_WorkflowStatus_Status",
            table: "WorkflowStatus",
            column: "Status");

        migrationBuilder.CreateIndex(
            name: "IX_Workspace_Creator",
            table: "Workspace",
            column: "Creator");

        migrationBuilder.CreateIndex(
            name: "IX_Workspace_Inherited",
            table: "Workspace",
            column: "Inherited");

        migrationBuilder.CreateIndex(
            name: "IX_Workspace_Key",
            table: "Workspace",
            column: "Key",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Workspace_Name",
            table: "Workspace",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Workspace_Owner",
            table: "Workspace",
            column: "Owner",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_WorkspaceBookmark_Owner_Workspace",
            table: "WorkspaceBookmark",
            columns: new[] { "Owner", "Workspace" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_WorkspaceBookmark_Workspace",
            table: "WorkspaceBookmark",
            column: "Workspace");

        migrationBuilder.CreateIndex(
            name: "IX_WorkspaceCategory_WorkspaceId",
            table: "WorkspaceCategory",
            column: "WorkspaceId");

        migrationBuilder.CreateIndex(
            name: "IX_WorkspaceTenant_WorkspaceId",
            table: "WorkspaceTenant",
            column: "WorkspaceId");

        migrationBuilder.CreateIndex(
            name: "IX_WqlHistory_Owner_Subject",
            table: "WqlHistory",
            columns: new[] { "Owner", "Subject" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AccessToken");

        migrationBuilder.DropTable(
            name: "Appointment");

        migrationBuilder.DropTable(
            name: "AppointmentCalendarSource");

        migrationBuilder.DropTable(
            name: "AppointmentParticipant");

        migrationBuilder.DropTable(
            name: "AppointmentResource");

        migrationBuilder.DropTable(
            name: "ApprovalDecision");

        migrationBuilder.DropTable(
            name: "ApprovalPolicy");

        migrationBuilder.DropTable(
            name: "Attachment");

        migrationBuilder.DropTable(
            name: "AuditDelta");

        migrationBuilder.DropTable(
            name: "AutomationJobStep");

        migrationBuilder.DropTable(
            name: "AutomationRuleBookmark");

        migrationBuilder.DropTable(
            name: "Branding");

        migrationBuilder.DropTable(
            name: "BusinessHourSlot");

        migrationBuilder.DropTable(
            name: "Change");

        migrationBuilder.DropTable(
            name: "ClassAllowedChild");

        migrationBuilder.DropTable(
            name: "CommentLike");

        migrationBuilder.DropTable(
            name: "CommentReaction");

        migrationBuilder.DropTable(
            name: "CustomQuickfilter");

        migrationBuilder.DropTable(
            name: "FieldOverride");

        migrationBuilder.DropTable(
            name: "FormDraft");

        migrationBuilder.DropTable(
            name: "FormElement");

        migrationBuilder.DropTable(
            name: "GroupPolicy");

        migrationBuilder.DropTable(
            name: "HierarchyPath");

        migrationBuilder.DropTable(
            name: "Holiday");

        migrationBuilder.DropTable(
            name: "IdentityGroupMembership");

        migrationBuilder.DropTable(
            name: "IdentitySession");

        migrationBuilder.DropTable(
            name: "ImportLink");

        migrationBuilder.DropTable(
            name: "ImportRun");

        migrationBuilder.DropTable(
            name: "InboundMail");

        migrationBuilder.DropTable(
            name: "InsightBookmark");

        migrationBuilder.DropTable(
            name: "InsightCategory");

        migrationBuilder.DropTable(
            name: "InsightView");

        migrationBuilder.DropTable(
            name: "IssuedObjectKey");

        migrationBuilder.DropTable(
            name: "KanbanBoardColumn");

        migrationBuilder.DropTable(
            name: "KanbanBoardSwimlane");

        migrationBuilder.DropTable(
            name: "KindDashboardWidget");

        migrationBuilder.DropTable(
            name: "MailInbox");

        migrationBuilder.DropTable(
            name: "MailMessage");

        migrationBuilder.DropTable(
            name: "Maintenance");

        migrationBuilder.DropTable(
            name: "McpConfirmation");

        migrationBuilder.DropTable(
            name: "NavigatorLink");

        migrationBuilder.DropTable(
            name: "ObjectAudienceShare");

        migrationBuilder.DropTable(
            name: "ObjectCreation");

        migrationBuilder.DropTable(
            name: "ObjectDraft");

        migrationBuilder.DropTable(
            name: "ObjectKeyAlias");

        migrationBuilder.DropTable(
            name: "ObjectOperationItem");

        migrationBuilder.DropTable(
            name: "ObjectPath");

        migrationBuilder.DropTable(
            name: "ObjectPlanning");

        migrationBuilder.DropTable(
            name: "ObjectRelation");

        migrationBuilder.DropTable(
            name: "ObjectRelationType");

        migrationBuilder.DropTable(
            name: "ObjectServiceRequest");

        migrationBuilder.DropTable(
            name: "ObjectShare");

        migrationBuilder.DropTable(
            name: "ObjectTag");

        migrationBuilder.DropTable(
            name: "ObjectView");

        migrationBuilder.DropTable(
            name: "ObjectVisit");

        migrationBuilder.DropTable(
            name: "ObjectWatcher");

        migrationBuilder.DropTable(
            name: "PasswordReset");

        migrationBuilder.DropTable(
            name: "PermissionAssignment");

        migrationBuilder.DropTable(
            name: "PluginSetting");

        migrationBuilder.DropTable(
            name: "Poll");

        migrationBuilder.DropTable(
            name: "PollVote");

        migrationBuilder.DropTable(
            name: "Priority");

        migrationBuilder.DropTable(
            name: "SavedSearch");

        migrationBuilder.DropTable(
            name: "ScimLink");

        migrationBuilder.DropTable(
            name: "SecondFactorRecoveryCode");

        migrationBuilder.DropTable(
            name: "ServicePortal");

        migrationBuilder.DropTable(
            name: "SignInPolicy");

        migrationBuilder.DropTable(
            name: "SlaEscalationLevel");

        migrationBuilder.DropTable(
            name: "SlaScopeRule");

        migrationBuilder.DropTable(
            name: "SlaTarget");

        migrationBuilder.DropTable(
            name: "TemplateClass");

        migrationBuilder.DropTable(
            name: "TemplateHierarchyNode");

        migrationBuilder.DropTable(
            name: "Transition");

        migrationBuilder.DropTable(
            name: "UserNotification");

        migrationBuilder.DropTable(
            name: "UserSession");

        migrationBuilder.DropTable(
            name: "Value");

        migrationBuilder.DropTable(
            name: "Webhook");

        migrationBuilder.DropTable(
            name: "Widget");

        migrationBuilder.DropTable(
            name: "WorkflowDraft");

        migrationBuilder.DropTable(
            name: "WorkflowStatus");

        migrationBuilder.DropTable(
            name: "WorkspaceBookmark");

        migrationBuilder.DropTable(
            name: "WorkspaceCategory");

        migrationBuilder.DropTable(
            name: "WorkspaceTenant");

        migrationBuilder.DropTable(
            name: "WqlHistory");

        migrationBuilder.DropTable(
            name: "Approval");

        migrationBuilder.DropTable(
            name: "AuditEvent");

        migrationBuilder.DropTable(
            name: "AutomationJob");

        migrationBuilder.DropTable(
            name: "AutomationRule");

        migrationBuilder.DropTable(
            name: "Commit");

        migrationBuilder.DropTable(
            name: "Comment");

        migrationBuilder.DropTable(
            name: "FormTab");

        migrationBuilder.DropTable(
            name: "ImportDefinition");

        migrationBuilder.DropTable(
            name: "KanbanBoard");

        migrationBuilder.DropTable(
            name: "KindDashboardColumn");

        migrationBuilder.DropTable(
            name: "ObjectOperation");

        migrationBuilder.DropTable(
            name: "Sprint");

        migrationBuilder.DropTable(
            name: "Organization");

        migrationBuilder.DropTable(
            name: "PollOption");

        migrationBuilder.DropTable(
            name: "Group");

        migrationBuilder.DropTable(
            name: "SecondFactor");

        migrationBuilder.DropTable(
            name: "SlaPolicy");

        migrationBuilder.DropTable(
            name: "TemplateHierarchy");

        migrationBuilder.DropTable(
            name: "Field");

        migrationBuilder.DropTable(
            name: "DashboardColumn");

        migrationBuilder.DropTable(
            name: "Status");

        migrationBuilder.DropTable(
            name: "Workflow");

        migrationBuilder.DropTable(
            name: "Category");

        migrationBuilder.DropTable(
            name: "Form");

        migrationBuilder.DropTable(
            name: "KindDashboard");

        migrationBuilder.DropTable(
            name: "Object");

        migrationBuilder.DropTable(
            name: "Calendar");

        migrationBuilder.DropTable(
            name: "Template");

        migrationBuilder.DropTable(
            name: "Insight");

        migrationBuilder.DropTable(
            name: "StatusCategory");

        migrationBuilder.DropTable(
            name: "SecurityLevel");

        migrationBuilder.DropTable(
            name: "Class");

        migrationBuilder.DropTable(
            name: "Workspace");

        migrationBuilder.DropTable(
            name: "Identity");

        migrationBuilder.DropTable(
            name: "Tenant");
    }
}
