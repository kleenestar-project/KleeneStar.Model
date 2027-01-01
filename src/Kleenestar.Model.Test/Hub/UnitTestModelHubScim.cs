using KleeneStar.Model;
using KleeneStar.Model.Entities;
using KleeneStar.Model.Settings;
using Microsoft.EntityFrameworkCore;

namespace Kleenestar.Model.Test.Hub
{
    /// <summary>
    /// Tests that the link of an account to its identity provider ends with the source it belongs
    /// to. It runs on a real SQLite file, because the source is compared by the database.
    /// </summary>
    [Collection("NonParallelTests")]
    public class UnitTestModelHubScim : IDisposable
    {
        private readonly string _directory = Path.Combine(Path.GetTempPath(), "kleenestar-scim-" + Guid.NewGuid().ToString("N"));
        private readonly DatabaseSettings _previous = ModelHub.DatabaseSettings;
        private readonly Guid _staysId = Guid.NewGuid();
        private readonly Guid _movesId = Guid.NewGuid();

        /// <summary>
        /// Points the model hub at a fresh SQLite file with two accounts and a group of the
        /// provider <c>entra</c>.
        /// </summary>
        public UnitTestModelHubScim()
        {
            Directory.CreateDirectory(_directory);

            ModelHub.DatabaseSettings = new DatabaseSettings
            {
                Provider = "Microsoft.Data.Sqlite",
                Assembly = "KleeneStar.Model.Sqlite",
                ConnectionString = $"Data Source={Path.Combine(_directory, "kleenestar.db")};Pooling=False"
            };

            var groupId = Guid.NewGuid();

            using (var db = ModelHub.CreateDbContext())
            {
                db.Database.EnsureCreated();
                db.Identities.Add(new Identity(_staysId) { Name = "Stays", Email = "stays@example.com", AuthenticationSource = "entra" });
                db.Identities.Add(new Identity(_movesId) { Name = "Moves", Email = "moves@example.com", AuthenticationSource = "entra" });
                db.Groups.Add(new Group(groupId) { Name = "Team" });
                db.SaveChanges();
            }

            var now = DateTime.UtcNow;

            ModelHub.SetScimLink(new ScimLink { Connection = "entra", IdentityId = _staysId, ExternalId = "stays", Created = now, Updated = now });
            ModelHub.SetScimLink(new ScimLink { Connection = "entra", IdentityId = _movesId, ExternalId = "moves", Created = now, Updated = now, Deleted = now });
            ModelHub.SetScimLink(new ScimLink { Connection = "entra", GroupId = groupId, ExternalId = "team", Created = now, Updated = now });
        }

        /// <summary>
        /// Restores the settings and removes the files.
        /// </summary>
        public void Dispose()
        {
            ModelHub.DatabaseSettings = _previous;

            try
            {
                Directory.Delete(_directory, recursive: true);
            }
            catch (IOException)
            {
                // a file still held is left to the cleanup of the temporary folder
            }

            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// An account that moves to another source loses its link for good, any other change of it
        /// keeps the link.
        /// </summary>
        [Fact]
        public void Update_RemovesTheLinkWithTheSource()
        {
            Change(_movesId, x => x.Name = "Renamed");
            Assert.Equal(["moves", "stays", "team"], Links());

            // another spelling is the same source
            Change(_movesId, x => x.AuthenticationSource = " Entra ");
            Change(_movesId, x => x.AuthenticationSource = "entra");
            Assert.Equal(["moves", "stays", "team"], Links());

            Change(_movesId, x => x.AuthenticationSource = null);
            Assert.Equal(["stays", "team"], Links());

            Change(_movesId, x => x.AuthenticationSource = "entra");
            Assert.Equal(["stays", "team"], Links());
        }

        /// <summary>
        /// A source written past the update, as the recovery of the administrator does, ends the
        /// link as well.
        /// </summary>
        [Fact]
        public void GetScimLinks_AnswersNoLinkOfAnotherSource()
        {
            using (var db = ModelHub.CreateDbContext())
            {
                db.Identities.Single(x => x.Id == _movesId).AuthenticationSource = null;
                db.SaveChanges();
            }

            Assert.Equal(["stays", "team"], Links());
            Assert.Empty(ModelHub.GetScimLinks("okta"));
        }

        /// <summary>
        /// Changes an account the way a manager does.
        /// </summary>
        /// <param name="id">The account.</param>
        /// <param name="change">The change.</param>
        private static void Change(Guid id, Action<Identity> change)
        {
            Identity account;

            using (var db = ModelHub.CreateDbContext())
            {
                account = db.Identities.AsNoTracking().Single(x => x.Id == id);
            }

            change(account);
            ModelHub.Update(account);
        }

        /// <summary>
        /// Returns the external ids the provider's connection has links of.
        /// </summary>
        /// <returns>The external ids, in order.</returns>
        private static IEnumerable<string> Links()
        {
            return ModelHub.GetScimLinks("entra").Select(x => x.ExternalId).Order();
        }
    }
}
