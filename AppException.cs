
namespace Collection_Task
{
    public class AppException : Exception
    {

    }
    public class EmailLengthException : Exception
    {
        public EmailLengthException(string msg) : base(msg) { }
    }
    public class PhoneLengthException : Exception
    {
        public PhoneLengthException(string msg) : base(msg) { }
    }
    public class InvalidEmailDomainException : Exception
    {
        public InvalidEmailDomainException(string msg) : base(msg) { }
    }

    public class InvalidCountryCodeException : Exception
    {
        public InvalidCountryCodeException(string msg) : base(msg) { }
    }
}
