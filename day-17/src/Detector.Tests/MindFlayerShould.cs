using NFluent;

namespace Detector.Tests;

public class MindFlayerDetectorTests
{
    [Theory]
    [InlineData(null, false)]
    [InlineData("", false)]
    [InlineData("UD-ABCDEF", false)]
    [InlineData("XX-ABC123", false)]
    [InlineData("UD-ZZZZZZ", true)]
    [InlineData("UD-A1", false)]
    [InlineData("UD-A1A1A1", true)]
    [InlineData("UD-A1A1A2", false)]
    [InlineData("UD-999999", true)]
    [InlineData("UD-11#99190", true)]
    [InlineData("UD-!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!", false)]
    [InlineData("UD-ABC$12", false)]
    [InlineData("UD-ZZZSBA", false)]
    [InlineData("UD-AAAAA!0", true)]
    [InlineData("UD-999000", true)]
    [InlineData("UD-993000", false)]
    public void Should_Detect_Signal(string? signal, bool expectedResult)
        => Check.That(signal.IsMindFlayerSignal())
            .Is(expectedResult);
}