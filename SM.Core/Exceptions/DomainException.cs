namespace SM.Core.Exceptions;

[Serializable]
public abstract class DomainException(string message) : SystemException(message);