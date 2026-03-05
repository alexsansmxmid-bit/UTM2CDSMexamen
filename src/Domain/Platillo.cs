namespace Domain;

public class Platillo
{
    public int Id { get; set; }
    public int RestauranteId { get; set; }
    
    public string Nombre
    {
        get;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("El nombre del platillo es obligatorio.");
            field = value;
        }
    } = string.Empty;

    public decimal Precio
    {
        get;
        set
        {
            if (value < 0)
                throw new ArgumentException("El precio del platillo no puede ser negativo.");
            field = value;
        }
    }
}
