namespace SupportTicketSystem.Common.Exceptions;

public sealed class BusinessRuleException : AppException
{
    public BusinessRuleException(string message) : base(message) { }
}
