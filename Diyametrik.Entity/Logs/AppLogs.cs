using Diyametrik.Entity.Enums;
using Microsoft.Extensions.Logging;

namespace Diyametrik.Entity.Logs
{
    public static partial class AppLogs
    {
        [LoggerMessage(EventName = "UserLoggedIn", Level = LogLevel.Information,
            Message = "User {UserId} was logged in.")]
        public static partial void UserLoggedIn(this ILogger logger, Guid userId);

        [LoggerMessage(EventName = "LoginFailed", Level = LogLevel.Information,
            Message = "User {UserId} could not be logged in.")]
        public static partial void LoginFailed(this ILogger logger, Guid userId);

        [LoggerMessage(EventName = "SessionRead", Level = LogLevel.Debug,
            Message = "Session of user {UserId} was read.")]
        public static partial void SessionRead(this ILogger logger, Guid userId);

        [LoggerMessage(EventName = "UsersRead", Level = LogLevel.Debug,
            Message = "{Count} of {TotalCount} users were read.")]
        public static partial void UsersRead(this ILogger logger, int count, int totalCount);

        [LoggerMessage(EventName = "UserCreated", Level = LogLevel.Information,
            Message = "User {TargetUserId} was created.")]
        public static partial void UserCreated(this ILogger logger, Guid targetUserId);

        [LoggerMessage(EventName = "UserPasswordUpdated", Level = LogLevel.Information,
            Message = "Password of user {TargetUserId} was updated.")]
        public static partial void UserPasswordUpdated(this ILogger logger, Guid targetUserId);

        [LoggerMessage(EventName = "UserDeleted", Level = LogLevel.Information,
            Message = "User {TargetUserId} was deleted.")]
        public static partial void UserDeleted(this ILogger logger, Guid targetUserId);

        [LoggerMessage(EventName = "PatientsRead", Level = LogLevel.Debug,
            Message = "{Count} of {TotalCount} patients were read.")]
        public static partial void PatientsRead(this ILogger logger, int count, int totalCount);

        [LoggerMessage(EventName = "PatientsExported", Level = LogLevel.Debug,
            Message = "{Count} patients were exported.")]
        public static partial void PatientsExported(this ILogger logger, int count);

        [LoggerMessage(EventName = "PatientFilterCountsRead", Level = LogLevel.Debug,
            Message = "{Count} patient filter counts were read.")]
        public static partial void PatientFilterCountsRead(this ILogger logger, int count);

        [LoggerMessage(EventName = "PatientRead", Level = LogLevel.Debug,
            Message = "Patient {PatientId} was read.")]
        public static partial void PatientRead(this ILogger logger, Guid patientId);

        [LoggerMessage(EventName = "PatientRiskSimulated", Level = LogLevel.Debug,
            Message = "Risk of patient {PatientId} was simulated.")]
        public static partial void PatientRiskSimulated(this ILogger logger, Guid patientId);

        [LoggerMessage(EventName = "PatientAgeGroupValuesRead", Level = LogLevel.Debug,
            Message = "Age group values of patient {PatientId} were read.")]
        public static partial void PatientAgeGroupValuesRead(this ILogger logger, Guid patientId);

        [LoggerMessage(EventName = "PatientCreated", Level = LogLevel.Information,
            Message = "Patient {PatientId} was created.")]
        public static partial void PatientCreated(this ILogger logger, Guid patientId);

        [LoggerMessage(EventName = "PatientUpdated", Level = LogLevel.Information,
            Message = "Patient {PatientId} was updated.")]
        public static partial void PatientUpdated(this ILogger logger, Guid patientId);

        [LoggerMessage(EventName = "PatientDeleted", Level = LogLevel.Information,
            Message = "Patient {PatientId} was deleted.")]
        public static partial void PatientDeleted(this ILogger logger, Guid patientId);

        [LoggerMessage(EventName = "MeasurementsRead", Level = LogLevel.Debug,
            Message = "{Count} measurements of patient {PatientId} were read.")]
        public static partial void MeasurementsRead(this ILogger logger, int count, Guid patientId);

        [LoggerMessage(EventName = "MeasurementCreated", Level = LogLevel.Information,
            Message = "Measurement {MeasurementId} of patient {PatientId} was created.")]
        public static partial void MeasurementCreated(this ILogger logger, Guid measurementId, Guid patientId);

        [LoggerMessage(EventName = "MeasurementDeleted", Level = LogLevel.Information,
            Message = "Measurement {MeasurementId} of patient {PatientId} was deleted.")]
        public static partial void MeasurementDeleted(this ILogger logger, Guid measurementId, Guid patientId);

        [LoggerMessage(EventName = "ChatMessagesRead", Level = LogLevel.Debug,
            Message = "{Count} of {TotalCount} chat messages were read.")]
        public static partial void ChatMessagesRead(this ILogger logger, int count, int totalCount);

        [LoggerMessage(EventName = "ChatMessageChartRead", Level = LogLevel.Debug,
            Message = "Chart of chat message {ChatMessageId} was read.")]
        public static partial void ChatMessageChartRead(this ILogger logger, Guid chatMessageId);

        [LoggerMessage(EventName = "ChatMessageCreated", Level = LogLevel.Information,
            Message = "Chat message {ChatMessageId} was created.")]
        public static partial void ChatMessageCreated(this ILogger logger, Guid chatMessageId);

        [LoggerMessage(EventName = "ChatMessageAnswerFailed", Level = LogLevel.Warning,
            Message = "Chat message {ChatMessageId} could not be answered.")]
        public static partial void ChatMessageAnswerFailed(this ILogger logger, Exception exception, Guid chatMessageId);

        [LoggerMessage(EventName = "ChatMessageUpdateFailed", Level = LogLevel.Warning,
            Message = "Chat message {ChatMessageId} could not be updated.")]
        public static partial void ChatMessageUpdateFailed(this ILogger logger, Exception exception, Guid chatMessageId);

        [LoggerMessage(EventName = "ChartCommentRead", Level = LogLevel.Debug,
            Message = "Chart comment {ChartCommentId} of chart {ChartType} was read.")]
        public static partial void ChartCommentRead(this ILogger logger, Guid chartCommentId, ChartType chartType);

        [LoggerMessage(EventName = "ChartCommentCreated", Level = LogLevel.Information,
            Message = "Chart comment {ChartCommentId} of chart {ChartType} was created.")]
        public static partial void ChartCommentCreated(this ILogger logger, Guid chartCommentId, ChartType chartType);

        [LoggerMessage(EventName = "ChartCommentSaveFailed", Level = LogLevel.Warning,
            Message = "Chart comment {ChartCommentId} could not be saved.")]
        public static partial void ChartCommentSaveFailed(this ILogger logger, Exception exception, Guid chartCommentId);

        [LoggerMessage(EventName = "DashboardRead", Level = LogLevel.Debug,
            Message = "Dashboard was read.")]
        public static partial void DashboardRead(this ILogger logger);

        [LoggerMessage(EventName = "ComparisonRead", Level = LogLevel.Debug,
            Message = "Comparison was read.")]
        public static partial void ComparisonRead(this ILogger logger);

        [LoggerMessage(EventName = "ManagementSummaryRead", Level = LogLevel.Debug,
            Message = "Management summary was read.")]
        public static partial void ManagementSummaryRead(this ILogger logger);

        [LoggerMessage(EventName = "VisitCreated", Level = LogLevel.Information,
            Message = "Visit {VisitId} was created.")]
        public static partial void VisitCreated(this ILogger logger, Guid visitId);

        [LoggerMessage(EventName = "VisitSaveFailed", Level = LogLevel.Warning,
            Message = "Visit of page {PageName} could not be saved.")]
        public static partial void VisitSaveFailed(this ILogger logger, Exception exception, string pageName);

        [LoggerMessage(EventName = "ChatModelFailed", Level = LogLevel.Warning,
            Message = "Chat model {ModelIndex} could not be used.")]
        public static partial void ChatModelFailed(this ILogger logger, Exception exception, int modelIndex);

        [LoggerMessage(EventName = "ChatModelAnswerMissed", Level = LogLevel.Warning,
            Message = "Chat model {ModelIndex} could not return an answer.")]
        public static partial void ChatModelAnswerMissed(this ILogger logger, int modelIndex);

        [LoggerMessage(EventName = "QueryFailed", Level = LogLevel.Warning,
            Message = "Query could not be run because of SQL error {ErrorNumber}.")]
        public static partial void QueryFailed(this ILogger logger, int errorNumber);

        [LoggerMessage(EventName = "RequestRejected", Level = LogLevel.Information,
            Message = "Request rejected with {ErrorCode}.")]
        public static partial void RequestRejected(this ILogger logger, string errorCode);

        [LoggerMessage(EventName = "RequestValidationFailed", Level = LogLevel.Information,
            Message = "Request rejected with {ErrorCode} for fields {FieldNames}.")]
        public static partial void RequestValidationFailed(this ILogger logger, string errorCode, IEnumerable<string> fieldNames);

        [LoggerMessage(EventName = "RequestThrottled", Level = LogLevel.Warning,
            Message = "Request rejected with {ErrorCode}.")]
        public static partial void RequestThrottled(this ILogger logger, string errorCode);

        [LoggerMessage(EventName = "RequestFailed", Level = LogLevel.Warning,
            Message = "Request failed with {ErrorCode}.")]
        public static partial void RequestFailed(this ILogger logger, Exception? exception, string errorCode);

        [LoggerMessage(EventName = "RequestCrashed", Level = LogLevel.Error,
            Message = "Request failed with {ErrorCode}.")]
        public static partial void RequestCrashed(this ILogger logger, Exception? exception, string errorCode);
    }
}
