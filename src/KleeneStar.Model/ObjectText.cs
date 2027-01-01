using System;

namespace KleeneStar.Model
{
    /// <summary>
    /// The texts an object carries itself, read without the rest of the record, for a search that
    /// looks at the words of every object.
    /// </summary>
    /// <param name="Id">The id of the object.</param>
    /// <param name="ClassId">The class of the object, which says what fields it has.</param>
    /// <param name="Key">The key.</param>
    /// <param name="Summary">The title.</param>
    /// <param name="Description">The description as it is stored: an editor document, a workbook or a plain text.</param>
    /// <param name="Updated">When the object was changed last (UTC).</param>
    public sealed record ObjectText(Guid Id, Guid ClassId, string Key, string Summary, string Description, DateTime Updated);
}
