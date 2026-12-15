using Xunit;
using static System.IO.File;

namespace Authentication.Tests
{
    public class SleighTests
    {
        [Fact]
        public void Validate_1_Million_Codes()
            => Assert.Equal(499_718,
                ReadLines("codes")
                    .Select(Sleigh.IsValidCode)
                    .Count(isValid => isValid)
            );

        [Fact]
        public void Validate_1_Million_Codes_With_V2()
            => Assert.Equal(499_718,
                ReadLines("codes")
                    .Select(SleighV2.IsValidCode)
                    .Count(isValid => isValid)
            );
        
        [Fact]
        public void Validate_1_Million_Codes_With_V3()
            => Assert.Equal(499_718,
                ReadLines("codes")
                    .Select(SleighV3.IsValidCode)
                    .Count(isValid => isValid)
            );
    }
}