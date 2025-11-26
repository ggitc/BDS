using System;

namespace ECommerceApp.Shared.Infrastructure.Exceptions
{
    public class BusinessException : Exception
    {
        public string Code { get; set; }

        public BusinessException(string code, string message) : base(message)
        {
            Code = code;
        }
    }

    public class NotFoundException : BusinessException
    {
        public NotFoundException(string resource, Guid id) 
            : base("NOT_FOUND", $"{resource} with id {id} not found")
        {
        }

        public NotFoundException(string message) 
            : base("NOT_FOUND", message)
        {
        }
    }

    public class InvalidOperationException : BusinessException
    {
        public InvalidOperationException(string code, string message) 
            : base(code, message)
        {
        }
    }

    public class UnauthorizedException : BusinessException
    {
        public UnauthorizedException(string message) 
            : base("UNAUTHORIZED", message)
        {
        }
    }

    public class ConflictException : BusinessException
    {
        public ConflictException(string code, string message) 
            : base(code, message)
        {
        }
    }
}
