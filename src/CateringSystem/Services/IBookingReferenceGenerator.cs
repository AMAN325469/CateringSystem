namespace CateringSystem.Services;

/// <summary>
/// Generates unique booking references in BMC-yyyyMMdd-NNNN format.
/// </summary>
public interface IBookingReferenceGenerator
{
    string Generate(DateTime? utcNow = null);
}
