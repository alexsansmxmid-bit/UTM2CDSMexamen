namespace Domain;

public class Usuario
{
    public int Id { get; set; }
    
    public string Nombre
    {
        get;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("El nombre de usuario es obligatorio.");
            field = value;
        }
    } = string.Empty;

    public string Direccion
    {
        get;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("La dirección de usuario es obligatoria.");
            field = value;
        }
    } = string.Empty;
}
