namespace ChudoObuv.Data;

public class InsufficientStockException : Exception
{
    public InsufficientStockException(string productTitle, string sizeText)
        : base($"Недостаточно товара на складе: {productTitle}, размер {sizeText}.")
    {
    }
}
