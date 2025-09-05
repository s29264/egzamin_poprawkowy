using System.Net;

namespace s29264_egzamin.Exceptions
{
    public class ConflictException : AppException
    {
        public ConflictException(string message) : base(message, HttpStatusCode.Conflict) { }
    }
}
