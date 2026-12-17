
namespace SAFQA_BL.Exceptions;

public abstract class ApiException : Exception
{
    protected ApiException(string code, string message)
        : base(message)
    {
        Code = code;
    }

    public string Code { get; }
}


// 1. Invalid input or request data.
public sealed class ValidationException : ApiException
{
    public ValidationException(string message) : base("VALIDATION_ERROR", message){}
}


// 2. Requested resource does not exist.
public sealed class ResourceNotFoundException : ApiException
{
    public ResourceNotFoundException(string resource)
        : base("RESOURCE_NOT_FOUND",$"The {resource} was not found."){}

    public ResourceNotFoundException(string resource, int id)
        : base("RESOURCE_NOT_FOUND",$"The {resource} with ID {id} was not found.") {}
}


// 3. Resource already exists.
public sealed class DuplicateResourceException : ApiException
{
    public DuplicateResourceException(string resource, string field)
        : base($"{resource.ToUpperInvariant()}_{field.ToUpperInvariant()}_EXISTS",$"The {resource} with this {field} already exists."){}
}


// 4. Business rule violation.
public sealed class BusinessRuleViolationException : ApiException
{
    public BusinessRuleViolationException(string code, string message)
        : base(code, message){}
}


// 5. Invalid lifecycle or status transition.
public sealed class InvalidStateTransitionException : ApiException
{
    public InvalidStateTransitionException(string resource,string currentState,string requestedState)
        : base("INVALID_STATE_TRANSITION",$"Cannot change {resource} from {currentState} to {requestedState}."){}
}


// 6. Operation is not allowed in the current business context.
public sealed class ForbiddenOperationException : ApiException
{
    public ForbiddenOperationException(string message)
        : base("FORBIDDEN_OPERATION", message){}
}


// 7. Concurrent modification or transaction conflict.
public sealed class ConcurrencyConflictException : ApiException
{
    public ConcurrencyConflictException(string message)
        : base("CONCURRENCY_CONFLICT", message){}
}


// 8. Resource exists but conflicts with the requested operation.
public sealed class ResourceConflictException : ApiException
{
    public ResourceConflictException(string code, string message)
        : base(code, message){}
}
