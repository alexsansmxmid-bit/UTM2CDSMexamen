using UTMmarket.Core.Entities;

namespace UTMmarket.Core.Entities;

/// <summary>
/// Criteria for filtering sales transactions.
/// Uses C# 14 Primary Constructors and 'field' for validation.
/// </summary>
public record SaleFilter(
    DateTime? StartDate = null,
    DateTime? EndDate = null,
    SaleStatus? Status = null,
    string? Folio = null)
{
    /// <summary>
    /// Ensures that the EndDate is not earlier than the StartDate.
    /// </summary>
    public DateTime? EndDate
    {
        get => field;
        init => field = (value < StartDate) 
            ? throw new ArgumentException("EndDate cannot be earlier than StartDate.") 
            : value;
    } = EndDate;
}
