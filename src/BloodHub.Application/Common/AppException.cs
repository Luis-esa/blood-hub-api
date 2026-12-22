namespace BloodHub.Application.Common;

public abstract class AppException(string message) : Exception(message);

public sealed class NotFoundException(string message) : AppException(message);

public sealed class ConflictException(string message) : AppException(message);

public sealed class PersistenceException(string message) : AppException(message);

public sealed class ValidationException(string message, IReadOnlyList<string>? errors = null) : AppException(message)
{
    public IReadOnlyList<string> Errors { get; } = errors ?? (message.Length == 0 ? [] : [message]);
}
