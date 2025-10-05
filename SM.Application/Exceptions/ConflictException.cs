namespace SM.Application.Exceptions;

public class ConflictException(string message, int statusCode = 409) : UseCaseException(message, statusCode) {
}