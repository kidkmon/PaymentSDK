using System;

namespace KaizenStore
{
    public class StoreException : Exception
    {
        public int StatusCode { get; }
        public StoreException(string message, int statusCode) : base(message)
        {
            StatusCode = statusCode;
        }
    }
}
