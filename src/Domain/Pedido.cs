namespace Domain;

public class Pedido
{
    public int IdPedido { get; set; }
    
    public int IdUsuario { get; set; }
    public Usuario? Usuario { get; set; }
    
    public DateTime FechaHora { get; set; } = DateTime.Now;

    public decimal CostoEnvio
    {
        get;
        set
        {
            if (value < 0)
                throw new ArgumentException("El costo de envío no puede ser negativo.");
            field = value;
        }
    } = 0m;
    
    public List<DetallePedido> Detalles { get; set; } = new();
}

public class DetallePedido
{
    public int IdDetalle { get; set; }
    
    public int IdPedido { get; set; }
    public Pedido? Pedido { get; set; }
    
    public int IdPlatillo { get; set; }

    public int Cantidad
    {
        get;
        set
        {
            if (value <= 0)
                throw new ArgumentException("La cantidad debe ser estrictamente mayor a 0.");
            field = value;
        }
    } = 1;

    public decimal Subtotal { get; set; }
}
