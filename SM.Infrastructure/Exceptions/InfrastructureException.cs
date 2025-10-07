namespace SM.Infrastructure.Exceptions;

public abstract class InfrastructureException(string error) : SystemException(error);

public class DeleteNotAllowedException(string error) : InfrastructureException(error);

public class DatabaseUpdateException(string error) : InfrastructureException(error);

public class ExternalServiceException(string error) : InfrastructureException(error);