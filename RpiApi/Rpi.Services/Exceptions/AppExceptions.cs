namespace Rpi.Services.Exceptions;

public abstract class AppException(string message) : Exception(message);

public sealed class NotFoundException(string message) : AppException(message);

public sealed class ForbiddenException(string message) : AppException(message);

public sealed class UnauthenticatedException(string message) : AppException(message);

public sealed class BusinessValidationException(string message) : AppException(message);
