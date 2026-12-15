namespace Authentication;

public static class SleighV3
{
    private const string Prefix = "ELF-";
    private const int RequiredLength = 19;
    private const int BlockLength = 4;
    private const char Separator = '-';

    private static ReadOnlySpan<int> BlockStarts => [4, 9, 14];
    private static ReadOnlySpan<int> SeparatorPositions => [8, 13];

    public static bool IsValidCode(string input) 
        => input
            .AsSpan()
            .Do(code => HasLayout(code)
                        && HasValidBlocks(code)
                        && code[^1] == ControlLetterFor(DigitSum(code)));
    
    private static bool HasLayout(ReadOnlySpan<char> code)
        => code.Length == RequiredLength
           && code.StartsWith(Prefix, StringComparison.Ordinal)
           && HasSeparators(code);

    private static bool HasSeparators(ReadOnlySpan<char> code)
    {
        foreach (var position in SeparatorPositions)
        {
            if (code[position] != Separator)
                return false;
        }

        return true;
    }

    private static bool HasValidBlocks(ReadOnlySpan<char> code)
    {
        foreach (var start in BlockStarts)
        {
            if (!IsBlock(code.Slice(start, BlockLength)))
                return false;
        }
        return true;
    }

    private static bool IsBlock(ReadOnlySpan<char> block)
        => char.IsAsciiLetterUpper(block[0])
           && char.IsAsciiLetterUpper(block[1])
           && char.IsAsciiDigit(block[2])
           && char.IsAsciiDigit(block[3]);

    private static int DigitSum(ReadOnlySpan<char> code)
    {
        var sum = 0;
        foreach (var start in BlockStarts)
            sum += code[start + 2] - '0' + (code[start + 3] - '0');

        return sum;
    }

    private static char ControlLetterFor(int digitSum) => digitSum % 2 == 0 ? 'X' : 'Z';
    
    extension(ReadOnlySpan<char> code)
    {
        private TResult Do<TResult>(Func<ReadOnlySpan<char>, TResult> function)
            => function(code);
    }
}