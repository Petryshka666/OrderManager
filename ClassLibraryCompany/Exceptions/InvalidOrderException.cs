using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;



namespace ClassLibraryCompany.Exceptions
{
    [Serializable]
    public class InvalidOrderException : Exception
    {
        public InvalidOrderException() { }
        public InvalidOrderException(string message) : base(message) { }
        public InvalidOrderException(string message, Exception inner) : base(message, inner) { }
        protected InvalidOrderException(SerializationInfo info, StreamingContext context) : base(info, context) { }
    }
}
