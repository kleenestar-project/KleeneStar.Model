using System;

namespace KleeneStar.Model
{
    /// <summary>
    /// The refusal of a change that was made on a revision of an object which is no longer its
    /// newest. Nothing was written.
    /// </summary>
    /// <param name="objectId">The object.</param>
    /// <param name="expected">The revision the change was made on.</param>
    /// <param name="actual">The newest revision.</param>
    /// <param name="innerException">What the database answered, or <see langword="null"/>.</param>
    public sealed class ObjectVersionConflictException(Guid objectId, int expected, int actual, Exception innerException = null)
        : InvalidOperationException($"The object was changed meanwhile: revision {actual} instead of {expected}.", innerException)
    {
        /// <summary>
        /// Gets the object.
        /// </summary>
        public Guid ObjectId { get; } = objectId;

        /// <summary>
        /// Gets the revision the change was made on.
        /// </summary>
        public int Expected { get; } = expected;

        /// <summary>
        /// Gets the newest revision.
        /// </summary>
        public int Actual { get; } = actual;
    }
}
