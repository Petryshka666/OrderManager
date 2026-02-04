using System;
using System.Runtime.Serialization;


namespace ClassLibraryCompany.Exceptions
{
    [Serializable]
    public class InvalidCustomerException : Exception
    {
        public InvalidCustomerException() { }
        public InvalidCustomerException(string message) : base(message) { }
        public InvalidCustomerException(string message, Exception inner) : base(message, inner) { }
        protected InvalidCustomerException(SerializationInfo info, StreamingContext context) : base(info, context) { }
    }
}
