namespace BloodHub.Domain.Validation;

public class DomainValidationException(string message) : Exception(message);
