using NFluent;

namespace GQS.Tests;

public class GqsParserShould
{
    [Theory]
    [InlineData("☃", -2)]
    [InlineData("❄", -1)]
    [InlineData("0", 0)]
    [InlineData("*", 1)]
    [InlineData("✦", 2)]
    [InlineData("✦*0❄", 274)]
    [InlineData("✦**", 56)]
    [InlineData("✦00*0❄✦", 31372)]
    public void Return_Its_Decimal_Representation(string gqs, int expectedValue)
        => Check.That(gqs.ToDecimal().Value)
            .IsEqualTo(expectedValue);

    [Theory]
    [InlineData("🎅")]
    [InlineData("*❄🧝")]
    [InlineData("✦00*0;❄")]
    public void Return_A_Failure_For_Invalid_GQS(string invalidGqs)
        => Check.That(invalidGqs.ToDecimal().Error)
            .IsEqualTo(invalidGqs);

    [Fact]
    public Task Report_Failing_Lines()
        => Verify(Parser.ParseFile("gqs.txt"));
}