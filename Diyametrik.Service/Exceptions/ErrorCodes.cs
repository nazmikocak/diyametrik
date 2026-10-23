namespace Diyametrik.Service.Exceptions
{
    /// <summary>
    /// The codes sent with every error. Standard codes use the HTTP status code; business rules use four digits.
    /// </summary>
    public static class ErrorCodes
    {
        public const string Prefix = "DM";

        public const string BadRequest = "DM-400";
        public const string Unauthorized = "DM-401";
        public const string NotFound = "DM-404";
        public const string TooManyRequests = "DM-429";
        public const string Unexpected = "DM-500";
        public const string ServiceUnavailable = "DM-503";

        public const string InvalidCredentials = "DM-1001";
        public const string EmailInUse = "DM-1002";
        public const string UserNotFound = "DM-1003";
        public const string ProtectedAccount = "DM-1004";

        public const string PatientNotFound = "DM-2001";
        public const string MeasurementNotFound = "DM-2002";
        public const string MeasurementDateInFuture = "DM-2003";
        public const string PatientAgeOutOfRange = "DM-2004";
        public const string MeasurementDateInUse = "DM-2005";
        public const string LastMeasurement = "DM-2006";

        public const string DailyQuestionLimitReached = "DM-3001";
        public const string ChatMessageNotFound = "DM-3002";
        public const string ChartWithoutComment = "DM-3003";
        public const string DailyRequestLimitReached = "DM-3004";
    }
}
