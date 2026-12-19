using System.Security.Cryptography;

namespace CateringSystem.Services;

/// <summary>
/// Cryptographically random booking reference generator (BMC-yyyyMMdd-NNNN).
/// </summary>
public class BookingReferenceGenerator : IBookingReferenceGenerator
{
    public string Generate(DateTime? utcNow = null)
    {
        var datePart = (utcNow ?? DateTime.UtcNow).ToString("yyyyMMdd");
        var randomPart = RandomNumberGenerator.GetInt32(1000, 10000);
        return $"BMC-{datePart}-{randomPart}";
    }
}
