using System.Text;
using CateringSystem.Infrastructure;

namespace CateringSystem.Tests;

public class CsvExportHelperTests
{
    [Theory]
    [InlineData("=SUM(A1:A2)", "\"'=SUM(A1:A2)\"")]
    [InlineData("+1234", "\"'+1234\"")]
    [InlineData("-1234", "\"'-1234\"")]
    [InlineData("@cmd", "\"'@cmd\"")]
    [InlineData("\tvalue", "\"'\tvalue\"")]
    [InlineData("Normal \"Quoted\" Text", "\"Normal \"\"Quoted\"\" Text\"")]
    [InlineData(null, "\"\"")]
    public void EscapeCell_NeutralizesFormulaInjectionAndEscapesQuotes(string? input, string expected)
    {
        Assert.Equal(expected, CsvExportHelper.EscapeCell(input));
    }

    [Fact]
    public void BuildCsv_IncludesUtf8BomAndRows()
    {
        var bytes = CsvExportHelper.BuildCsv(
            ["Ref", "Customer"],
            [("BMC-1", "=HACK")],
            r => [r.Item1, r.Item2]);

        var text = Encoding.UTF8.GetString(bytes.Skip(3).ToArray());
        Assert.Contains("\"Ref\",\"Customer\"", text);
        Assert.Contains("\"BMC-1\",\"'=HACK\"", text);
    }
}
