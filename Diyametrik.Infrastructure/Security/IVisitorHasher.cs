namespace Diyametrik.Infrastructure.Security
{
    /// <summary>
    /// Recognizes a visitor for one day without storing who it is.
    /// </summary>
    public interface IVisitorHasher
    {
        /// <summary>
        /// Returns the HMAC-SHA256 hash of the address, the browser and the day.
        /// </summary>
        /// <remarks>The same visitor has another hash on the next day, so the visits of two days cannot be joined.</remarks>
        string Hash(string ipAddress, string userAgent, DateOnly day);
    }
}
