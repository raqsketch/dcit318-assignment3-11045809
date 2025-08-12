using System;

namespace SchoolGradingSystem.Exceptions
{
    public class CustomMissingFieldException : Exception
    {
        public CustomMissingFieldException(string message) : base(message) { }
    }
}
