namespace Ecclesia.Application.Common.Exceptions;
public sealed class AppValidationException : AppException
{
    public AppValidationException(string message)
        : base(message, 400)
    {
    }
}