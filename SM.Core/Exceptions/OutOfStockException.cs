namespace SM.Core.Exceptions;

public class OutOfStockException(string message) : DomainException(message) {
  
}