namespace SM.Application.Exceptions;

public class UseCaseException(string message, int statusCode = 400) : SystemException(message) {
  public int StatusCode { get; } = statusCode;
}