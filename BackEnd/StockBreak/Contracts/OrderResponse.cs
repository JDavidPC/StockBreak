namespace StockBreak.Contracts;

public class OrderResponse
{
    public int Id { get; set; }
    public int ProductoId { get; set; }
    public DateTime FechaSolicitud { get; set; }
    public int Cantidad { get; set; }
    public string Estado { get; set; } = string.Empty;
}

