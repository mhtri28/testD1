namespace SM.Application.Exceptions;

public class BadRequestException(string message, int statusCode = 400) : UseCaseException(message, statusCode) {
}