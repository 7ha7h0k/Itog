using ChudoObuv.Services;

namespace ChudoObuv.Models;

public class OrderSummary
{
    public int OrderId { get; set; }

    public DateTime OrderDate { get; set; }

    public int ClientId { get; set; }

    public string ClientFullName { get; set; }

    public decimal TotalAmount { get; set; }

    public int TotalPairs { get; set; }

    public string TotalText
    {
        get { return MoneyFormatter.Format(TotalAmount); }
    }
}
