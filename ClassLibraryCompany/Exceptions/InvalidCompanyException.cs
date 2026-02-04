using System;
using System.Runtime.Serialization;


namespace ClassLibraryCompany.Exceptions
{
    [Serializable]
    public class InvalidCompanyException : Exception
    {
        public InvalidCompanyException() { }  //исключение без сообщения
        public InvalidCompanyException(string message) : base(message) { }//исключение с сообщение
        public InvalidCompanyException(string message, Exception inner) : base(message, inner) { }//конструктор с сообщением и вложенным исключением inner - исключение которое я оборачиваю в свое исключение. сохраняется цепочка ошибок
        protected InvalidCompanyException(SerializationInfo info, StreamingContext context) : base(info, context) { }//конструктор для десериализации, используется только при восстановлении исключения из сериализованного состояния (например, из файла, сети), то есть нужен только если исключение само сериализуется/десериализуется
    }
}
