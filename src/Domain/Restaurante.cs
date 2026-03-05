namespace Domain;

public class Restaurante
{
    public int Id { get; set; }
    
    public string Nombre
    {
        get;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("El nombre es obligatorio.");
            field = value;
        }
    } = string.Empty;

    public string? Especialidad { get; set; }
    
    public TimeSpan HorarioApertura { get; set; }
    public TimeSpan HorarioCierre { get; set; }

    public List<Platillo> Menu { get; set; } = new();
}

// C# 14 Extension property equivalent (Extension Types feature)
// Note: Based on C# 14 proposals for extension members.
public static class RestauranteExtensions
{
    public static bool IsRestauranteAbierto(this Restaurante restaurante)
    {
        var now = DateTime.Now.TimeOfDay;
        if (restaurante.HorarioApertura <= restaurante.HorarioCierre)
        {
            return now >= restaurante.HorarioApertura && now <= restaurante.HorarioCierre;
        }
        return now >= restaurante.HorarioApertura || now <= restaurante.HorarioCierre;
    }
}
