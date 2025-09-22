using System.Net;

namespace Domain.Exceptions
{
    [Serializable]
    public class DomainException: Exception
    {
        public DomainException(string message, HttpStatusCode? statusCode = null) : base(message)
        {
            StatusCode = statusCode ?? HttpStatusCode.BadGateway;
        }


        public DomainException(string message, string[]? errors = null, HttpStatusCode? statusCode = null) : base(message)
        {
            Errors = errors;
            StatusCode = statusCode ?? HttpStatusCode.BadRequest;
        }


        public string[]? Errors { get; }


        public HttpStatusCode StatusCode { get; }

    }
}
