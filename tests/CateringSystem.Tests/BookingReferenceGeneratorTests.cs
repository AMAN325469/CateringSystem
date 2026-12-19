using System.Text.RegularExpressions;
using CateringSystem.Services;

namespace CateringSystem.Tests;

public class BookingReferenceGeneratorTests
{
    [Fact]
    public void Generate_ProducesExpectedFormat()
    {
        var generator = new BookingReferenceGenerator();
        var fixedDate = new DateTime(2026, 12, 19, 10, 0, 0, DateTimeKind.Utc);

        var reference = generator.Generate(fixedDate);

        Assert.Matches(new Regex(@"^BMC-20261219-\d{4}$"), reference);
    }

    [Fact]
    public void Generate_ProducesHighEntropyAcrossCalls()
    {
        var generator = new BookingReferenceGenerator();
        var set = Enumerable.Range(0, 200)
            .Select(_ => generator.Generate())
            .ToHashSet();

        Assert.True(set.Count > 180);
    }
}
