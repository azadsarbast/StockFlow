namespace StockFlow.Core.Exceptions;

public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
}

public class InsufficientStockException : DomainException
{
    public string ProductName { get; }
    public decimal Available { get; }
    public decimal Requested { get; }

    public InsufficientStockException(string productName, decimal available, decimal requested)
        : base($"الرصيد غير كافٍ للمنتج '{productName}'. المتاح: {available}، المطلوب: {requested}.")
    {
        ProductName = productName;
        Available = available;
        Requested = requested;
    }
}

public class DuplicateIdentifierException : DomainException
{
    public DuplicateIdentifierException(string fieldName, string value)
        : base($"القيمة '{value}' مستخدمة مسبقاً في حقل '{fieldName}'.") { }
}