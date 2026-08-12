namespace SupportTicketSystem.Common.Exceptions;

public sealed class InvalidCredentialsException : AppException
{
    public InvalidCredentialsException() : base("Invalid email or password.") { }
}
