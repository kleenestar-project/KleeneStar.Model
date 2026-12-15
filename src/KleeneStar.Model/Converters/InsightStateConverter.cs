using KleeneStar.Model.Entities;
using System;
using System.Linq;
using WebExpress.WebApp.WebRestApi;

namespace KleeneStar.Model.Converters
{
    /// <summary>
    /// Converts between the GUID identifier used by REST clients and the strongly typed
    /// <see cref="InsightState"/> enumeration.
    /// </summary>
    /// <remarks>
    /// Without it the record reached the state selection of the edit and clone dialogs as the
    /// enum's number, which names none of its options (they are keyed by
    /// <see cref="InsightStateExtensions.Id(InsightState)"/>), so the dialog opened with the state
    /// unassigned.
    /// </remarks>
    public class InsightStateConverter : IRestValueConverter
    {
        /// <summary>
        /// Converts a raw selection value (a semicolon-separated list of GUID ids as emitted by
        /// the REST selection control, or a state's name or number) into the matching
        /// <see cref="InsightState"/>. A value that names no state falls back to
        /// <see cref="InsightState.Active"/>; the insight endpoint refuses such a value before it
        /// is bound. <c>null</c> input returns <c>null</c>.
        /// </summary>
        /// <param name="rawValue">The raw value submitted by the client.</param>
        /// <param name="targetType">The declared target type. Ignored — the converter always
        /// produces an <see cref="InsightState"/> when the input is a string.</param>
        /// <returns>The strongly typed <see cref="InsightState"/>, or <c>null</c>.</returns>
        public object FromRaw(object rawValue, Type targetType)
        {
            if (rawValue is null)
            {
                return null;
            }

            if (rawValue is string s)
            {
                var first = s.Split(";", StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => x.Trim())
                    .FirstOrDefault(x => x.Length > 0);

                if (Guid.TryParse(first, out var id))
                {
                    return Enum.GetValues<InsightState>().FirstOrDefault(x => x.Id() == id, InsightState.Active);
                }

                return Enum.TryParse<InsightState>(first, true, out var parsed) && Enum.IsDefined(parsed)
                    ? parsed
                    : InsightState.Active;
            }

            return rawValue;
        }

        /// <summary>
        /// Converts an <see cref="InsightState"/> to its raw GUID id so the REST selection
        /// control can pre-select the matching option. Any unrecognized value falls back to
        /// <see cref="InsightState.Active"/>'s id.
        /// </summary>
        /// <param name="value">The strongly typed value.</param>
        /// <param name="sourceType">The declared source type. Ignored.</param>
        /// <returns>The GUID identifier of the state.</returns>
        public object ToRaw(object value, Type sourceType)
        {
            return value is InsightState state && Enum.IsDefined(state)
                ? state.Id()
                : InsightState.Active.Id();
        }
    }
}
