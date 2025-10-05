namespace SM.Application.Exceptions;

public class NotFoundException(string message, int statusCode = 404) : UseCaseException(message, statusCode) {
}