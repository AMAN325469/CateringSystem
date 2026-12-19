namespace CateringSystem.Infrastructure;

/// <summary>
/// Strongly-typed brand configuration bound from appsettings.json "Brand".
/// </summary>
public class BrandOptions
{
    public const string SectionName = "Brand";

    public string Name { get; set; } = "Rasoi Royale Catering";
    public string Phone { get; set; } = "+91 98110 45210";
    public string Email { get; set; } = "hello@rasoiroyale.example.com";
    public string Address { get; set; } = "Plot 42, Raj Nagar District Centre, Ghaziabad, UP 201002";
    public string Tagline { get; set; } = "Royal Indian Hospitality for Every Celebration";
}
