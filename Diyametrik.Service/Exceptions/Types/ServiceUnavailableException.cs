namespace Diyametrik.Service.Exceptions.Types
{
    public sealed class ServiceUnavailableException : Exception
    {
        public ServiceUnavailableException(string message, string code, Exception? innerException = null) : base(message, innerException)
        {
            Code = code;
        }


        public string Code { get; }
    }
}
