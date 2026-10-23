using Microsoft.SqlServer.TransactSql.ScriptDom;

namespace Diyametrik.Infrastructure.Utilities
{
    /// <summary>
    /// Reads a query of the chat agent with the T-SQL parser and refuses everything but one plain <c>SELECT</c>.
    /// </summary>
    public static class QueryValidator
    {
        private const string SchemaName = "ai";
        private const int MaximumLength = 4000;

        private static readonly HashSet<string> Views = new(StringComparer.OrdinalIgnoreCase) { "patients" };

        // Functions that only calculate; the others can read the server, the user or the system tables.
        private static readonly HashSet<string> Functions = new(StringComparer.OrdinalIgnoreCase)
        {
            "AVG", "COUNT", "COUNT_BIG", "MAX", "MIN", "STDEV", "STDEVP", "SUM", "VAR", "VARP", "STRING_AGG", "APPROX_COUNT_DISTINCT",
            "CUME_DIST", "DENSE_RANK", "FIRST_VALUE", "LAG", "LAST_VALUE", "LEAD", "NTILE", "PERCENT_RANK", "PERCENTILE_CONT",
            "PERCENTILE_DISC", "RANK", "ROW_NUMBER",
            "ABS", "CEILING", "EXP", "FLOOR", "GREATEST", "LEAST", "LOG", "LOG10", "POWER", "ROUND", "SIGN", "SQRT", "SQUARE",
            "CHARINDEX", "CHOOSE", "CONCAT", "CONCAT_WS", "FORMAT", "ISNULL", "LEN", "LOWER", "LTRIM", "REPLACE", "RTRIM", "STR",
            "SUBSTRING", "TRIM", "UPPER"
        };


        /// <summary>
        /// Checks a query before it reaches the database.
        /// </summary>
        /// <param name="query">The query that the model has written.</param>
        /// <param name="isSortRequired">Whether the order of the rows matters, as in most charts.</param>
        /// <returns>The reason of the refusal, written for the model, or <c>null</c> when the query may run.</returns>
        public static string? Validate(string query, bool isSortRequired = false)
        {
            if (string.IsNullOrWhiteSpace(query) || query.Length > MaximumLength)
            {
                return $"The query must have 1 to {MaximumLength} characters.";
            }

            using var reader = new StringReader(query);
            var fragment = new TSql160Parser(initialQuotedIdentifiers: true).Parse(reader, out var errors);
            if (errors.Count > 0)
            {
                return $"The query cannot be read: {errors[0].Message}";
            }

            if (fragment is not TSqlScript { Batches: [{ Statements: [SelectStatement selectStatement] }] })
            {
                return "Only one SELECT statement is allowed.";
            }

            if (isSortRequired && selectStatement.QueryExpression.OrderByClause is null)
            {
                return "The chart draws the rows in their order. Add an ORDER BY to the query, for Heatmap one that sorts both groups.";
            }

            var visitor = new QueryVisitor(selectStatement);
            selectStatement.Accept(visitor);
            return visitor.Error;
        }


        private sealed class QueryVisitor : TSqlFragmentVisitor
        {
            private readonly HashSet<string> _commonTableNames;


            internal QueryVisitor(SelectStatement selectStatement)
            {
                _commonTableNames = new HashSet<string>(
                    selectStatement.WithCtesAndXmlNamespaces?.CommonTableExpressions.Select(expression => expression.ExpressionName.Value) ?? [],
                    StringComparer.OrdinalIgnoreCase);
            }


            internal string? Error { get; private set; }


            /// <inheritdoc />
            public override void Visit(TSqlFragment node)
            {
                Error ??= node switch
                {
                    SelectStatement { Into: not null } => "SELECT INTO is not allowed.",
                    NamedTableReference table          => CheckTable(table),
                    JoinTableReference or JoinParenthesisTableReference or QueryDerivedTable or InlineDerivedTable or PivotedTableReference or UnpivotedTableReference => null,
                    TableReference                     => "Read only from the views of the ai schema.",
                    FunctionCall function              => CheckFunction(function),
                    GlobalVariableExpression or VariableReference => "Variables are not allowed.",
                    ParameterlessCall or OdbcFunctionCall or NextValueForExpression => "This system function is not allowed.",
                    OptimizerHint or TableHint         => "Hints are not allowed.",
                    UserDataTypeReference              => "Only the built-in data types are allowed.",
                    _                                  => null
                };
            }


            private string? CheckTable(NamedTableReference table)
            {
                var name = table.SchemaObject;
                if (name.Identifiers.Count is 1 && _commonTableNames.Contains(name.BaseIdentifier.Value))
                {
                    return null;
                }

                var isView = name.Identifiers.Count is 2
                    && name.SchemaIdentifier.Value.Equals(SchemaName, StringComparison.OrdinalIgnoreCase)
                    && Views.Contains(name.BaseIdentifier.Value);

                return isView ? null : "Read only from the views of the ai schema, such as ai.patients.";
            }


            private static string? CheckFunction(FunctionCall function)
            {
                return function.CallTarget is null && Functions.Contains(function.FunctionName.Value)
                    ? null
                    : $"The function {function.FunctionName.Value} is not allowed.";
            }
        }
    }
}
