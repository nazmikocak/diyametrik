using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Diyametrik.Infrastructure.Settings;
using Microsoft.Extensions.Options;

namespace Diyametrik.Infrastructure.Security
{
    public sealed class VisitorHasher : IVisitorHasher
    {
        private readonly byte[] _key;


        public VisitorHasher(IOptions<VisitorSettings> settings)
        {
            _key = Convert.FromBase64String(settings.Value.HashKey);
        }


        /// <inheritdoc />
        public string Hash(string ipAddress, string userAgent, DateOnly day)
        {
            var text = $"{day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}\n{ipAddress}\n{userAgent}";
            return Convert.ToHexStringLower(HMACSHA256.HashData(_key, Encoding.UTF8.GetBytes(text)));
        }
    }
}
