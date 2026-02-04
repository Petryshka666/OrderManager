using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibraryCompany.Exceptions
{
    [Serializable]
    public class InvalidProductException : Exception
    {
        public InvalidProductException() { }
        public InvalidProductException(string message) : base(message) { }
        public InvalidProductException(string message, Exception inner) : base(message, inner) { }
        protected InvalidProductException(SerializationInfo info, StreamingContext context) : base(info, context) { }
    }
}
