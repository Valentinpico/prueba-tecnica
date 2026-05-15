namespace InventoryManagement.Api.Common.Exceptions;

public class UnprocessableException(string message) : Exception(message);
