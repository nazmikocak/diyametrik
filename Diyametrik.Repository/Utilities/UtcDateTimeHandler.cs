using System.Data;
using Dapper;

namespace Diyametrik.Repository.Utilities
{
    /// <summary>
    /// Marks the date and time values read from the database as UTC, because <c>DATETIME2</c> does not carry a time zone.
    /// </summary>
    public sealed class UtcDateTimeHandler : SqlMapper.TypeHandler<DateTime>
    {
        /// <inheritdoc />
        public override void SetValue(IDbDataParameter parameter, DateTime value)
        {
            parameter.DbType = DbType.DateTime2;
            parameter.Value = value;
        }


        /// <inheritdoc />
        public override DateTime Parse(object value)
        {
            return DateTime.SpecifyKind((DateTime)value, DateTimeKind.Utc);
        }
    }
}
