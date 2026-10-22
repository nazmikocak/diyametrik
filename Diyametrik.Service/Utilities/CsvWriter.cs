using System.Text;

namespace Diyametrik.Service.Utilities
{
    /// <summary>
    /// Writes a table as a CSV file that opens correctly in the Turkish version of Excel.
    /// </summary>
    public static class CsvWriter
    {
        /// <summary>
        /// Joins the cells with semicolons and starts the file with the byte order mark.
        /// </summary>
        public static byte[] Write(IEnumerable<IReadOnlyList<string>> rows)
        {
            var text = new StringBuilder();
            foreach (var row in rows)
            {
                // A spreadsheet runs a cell that begins with one of these characters as a formula.
                var cells = row.Select(cell => cell.Length > 0 && "=+-@\t\r".Contains(cell[0]) ? $"'{cell}" : cell);
                text.AppendJoin(';', cells.Select(cell => $"\"{cell.Replace("\"", "\"\"")}\"")).Append("\r\n");
            }

            return [.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(text.ToString())];
        }
    }
}
