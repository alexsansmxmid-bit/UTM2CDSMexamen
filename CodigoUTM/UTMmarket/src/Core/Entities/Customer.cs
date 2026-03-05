namespace UTMmarket.Core.Entities;

/// <summary>
/// Representa a un cliente del mercado.
/// </summary>
public class Customer
{
    /// <summary>
    /// Identificador único del cliente.
    /// </summary>
    public int CustomerId { get; set; }

    /// <summary>
    /// Nombre completo del cliente.
    /// </summary>
    public required string FullName { get; set; }

    /// <summary>
    /// Correo electrónico del cliente con validación mediante 'field' (C# 14).
    /// </summary>
    public required string Email
    {
        get => field;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || !value.Contains("@"))
            {
                throw new ArgumentException("El email proporcionado no es válido (debe contener '@').", nameof(Email));
            }
            field = value;
        }
    }

    /// <summary>
    /// Indica si el cliente está activo en el sistema.
    /// </summary>
    public bool IsActive { get; set; } = true;
}
