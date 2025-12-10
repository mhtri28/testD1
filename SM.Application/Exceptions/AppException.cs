using FluentValidation.Results;

namespace SM.Application.Exceptions;

public abstract class AppException(string error) : SystemException(error);

public class BadRequestException(string error) : AppException(error);

public class UnauthorizedException(string error) : AppException(error);

public class ForbiddenException(string error) : AppException(error);

public class NotFoundException(string error) : AppException(error);

public class ConflictException(string error) : AppException(error);

public class UnprocessableException(string error) : AppException(error);

public class AppValidationException : AppException {
  public AppValidationException(List<ValidationFailure> failures)
    : base(failures.FirstOrDefault()?.ErrorMessage ?? "Dữ liệu đầu vào không hợp lệ!") {
    Details = failures
      .GroupBy(f => char.ToLowerInvariant(f.PropertyName[0]) + f.PropertyName[1..])
      .ToDictionary(
        g => g.Key,
        g => g.Select(e => e.ErrorMessage).ToArray()
      );
  }

  public IDictionary<string, string[]> Details { get; }
}