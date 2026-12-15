using System.Text.RegularExpressions;

namespace Authentication;

public static partial class SleighV2
{
    public static bool IsValidCode(string input)
        => ValidateSyntax(input) && ValidateKeySafely(input);

    private static bool ValidateSyntax(string input)
        => SleighValidationRegex().IsMatch(input);

    // Pour comprendre cette regex tu peux ouvrir cette page : https://regexper.com/#%5EELF-%28%3F%3A%5BA-Z%5D%7B2%7D%5B0-9%5D%7B2%7D-%29%7B2%7D%5BA-Z%5D%7B2%7D%5B0-9%5D%7B2%7D%5BXZ%5D%24
    [GeneratedRegex("^ELF-(?:[A-Z]{2}[0-9]{2}-){2}[A-Z]{2}[0-9]{2}[XZ]$", RegexOptions.Compiled)]
    private static partial Regex SleighValidationRegex();

    private static bool ValidateKeySafely(string code)
        => IsPair(Sum(code))
            ? code[^1] == 'X'
            : code[^1] == 'Z';

    private static int Sum(string code)
        => code
            .Where(char.IsDigit)
            .Aggregate(0, (sum, c) => sum + c);

    private static bool IsPair(int number) => number % 2 == 0;
}