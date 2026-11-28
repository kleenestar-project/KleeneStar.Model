using KleeneStar.Model.Entities;
using WebExpress.WebApp.WebRestApi;

namespace Kleenestar.Model.Test.Converters
{
    /// <summary>
    /// Verifies that class switches bind the values submitted by the REST form.
    /// </summary>
    public class UnitTestClassFormConverters
    {
        /// <summary>
        /// Verifies that checkbox strings and JSON booleans update the class flags.
        /// </summary>
        /// <param name="name">The class property submitted by the form.</param>
        /// <param name="raw">The submitted checkbox value.</param>
        /// <param name="expected">The expected value after binding.</param>
        [Theory]
        [InlineData(nameof(Class.IsAbstract), "on", true)]
        [InlineData(nameof(Class.IsAbstract), "false", false)]
        [InlineData(nameof(Class.IsAbstract), true, true)]
        [InlineData(nameof(Class.IsAbstract), false, false)]
        [InlineData(nameof(Class.IsBlueprint), "on", true)]
        [InlineData(nameof(Class.IsBlueprint), false, false)]
        [InlineData(nameof(Class.Sealed), "on", true)]
        [InlineData(nameof(Class.Sealed), false, false)]
        [InlineData(nameof(Class.PortalVisible), "on", true)]
        [InlineData(nameof(Class.PortalVisible), false, false)]
        public void BindTo_UpdatesCheckboxFlag(string name, object raw, bool expected)
        {
            // arrange
            var item = new Class();
            var property = typeof(Class).GetProperty(name);
            property.SetValue(item, !expected);
            var payload = new RestApiCrudFormData { [name] = raw };

            // act
            payload.BindTo(item);

            // validation
            Assert.Equal(expected, property.GetValue(item));
        }

        /// <summary>
        /// Verifies that an omitted switch keeps its stored value during partial updates.
        /// </summary>
        [Fact]
        public void BindTo_OmittedFlagIsUnchanged()
        {
            // arrange
            var item = new Class { IsAbstract = true };
            var payload = new RestApiCrudFormData { [nameof(Class.Name)] = "Renamed" };

            // act
            payload.BindTo(item);

            // validation
            Assert.True(item.IsAbstract);
            Assert.Equal("Renamed", item.Name);
        }
    }
}
