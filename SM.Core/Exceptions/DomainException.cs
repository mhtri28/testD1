namespace SM.Core.Exceptions;

public abstract class DomainException(string error) : SystemException(error);

public class InvalidPromotionException(string error) : DomainException(error);

public class InvalidStatusChangeException(string error) : DomainException(error);

public class OutOfStockException(string error) : DomainException(error);

public class PromotionUpdateException(string error) : DomainException(error);