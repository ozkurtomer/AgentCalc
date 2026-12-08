using System.Text.Json;
using AgentCalc;
using Xunit;

public class CalculatorTests
{
    static string Run(string name, double? a = null, double? b = null)
    {
        var args = new Dictionary<string, double>();
        if (a is not null) args["a"] = a.Value;
        if (b is not null) args["b"] = b.Value;
        using var doc = JsonDocument.Parse(JsonSerializer.Serialize(args));
        return Calculator.Run(name, doc.RootElement.Clone());
    }

    [Theory]
    [InlineData("topla", 2, 3, "5")]
    [InlineData("cikar", 2, 3, "-1")]
    [InlineData("carp", 4, 2.5, "10")]
    [InlineData("bol", 7, 2, "3.5")]
    [InlineData("us", 2, 10, "1024")]
    [InlineData("mod", 17, 5, "2")]
    [InlineData("tamBolum", 17, 5, "3")]
    [InlineData("yuzde", 200, 15, "30")]
    [InlineData("yuzdeOrani", 30, 200, "15")]
    [InlineData("ebob", 12, 18, "6")]
    [InlineData("ekok", 4, 6, "12")]
    [InlineData("hipotenus", 3, 4, "5")]
    public void TwoArgumentTools(string tool, double a, double b, string expected)
        => Assert.Equal(expected, Run(tool, a, b));

    [Theory]
    [InlineData("kare", 9, "81")]
    [InlineData("karekok", 81, "9")]
    [InlineData("faktoriyel", 5, "120")]
    [InlineData("fibonacci", 10, "55")]
    [InlineData("asalMi", 97, "1")]
    [InlineData("asalMi", 91, "0")]
    [InlineData("mutlak", -4, "4")]
    [InlineData("yuvarla", 2.5, "3")]
    public void OneArgumentTools(string tool, double a, string expected)
        => Assert.Equal(expected, Run(tool, a));

    [Fact]
    public void OddRootOfNegativeNumberIsReal()
        => Assert.Equal(-2, double.Parse(Run("kok", -8, 3), System.Globalization.CultureInfo.InvariantCulture), 10);

    [Fact]
    public void EvenRootOfNegativeNumberIsUndefined()
        => Assert.Equal("Bu işlemin sonucu tanımlı değil.", Run("kok", -16, 2));

    [Theory]
    [InlineData("bol", 1, 0)]
    [InlineData("mod", 1, 0)]
    [InlineData("log", -1, 10)]
    [InlineData("ebob", 1.5, 2)]
    public void InvalidInputThrowsFriendlyError(string tool, double a, double b)
        => Assert.Throws<InvalidOperationException>(() => Run(tool, a, b));

    [Fact]
    public void HugePrimeCheckIsRejectedInsteadOfHanging()
        => Assert.Throws<InvalidOperationException>(() => Run("asalMi", 9_000_000_000_000_000_000));

    [Fact]
    public void UnknownToolIsReported()
        => Assert.StartsWith("Bilinmeyen araç", Run("sil"));

    [Fact]
    public void EveryToolHasASchema()
    {
        foreach (var t in Calculator.Tools)
            Assert.NotNull(Calculator.Schema(t));
        Assert.Equal(Calculator.Tools.Count, Calculator.Tools.Select(t => t.Name).Distinct().Count());
    }
}
