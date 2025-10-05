namespace SM.Application.Exceptions;

public class UnprocessableEntityException(string message, int statusCode = 422)
  : UseCaseException(message, statusCode) {
}