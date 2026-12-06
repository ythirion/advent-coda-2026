using System.Text.RegularExpressions;
using CSharpFunctionalExtensions;

namespace GQS;

public static class ParserExtensions
{
    private static readonly Dictionary<char, int> Symbols = new()
    {
        {'☃', -2},
        {'❄', -1},
        {'0', 0},
        {'*', 1},
        {'✦', 2}
    };

    // Crée 1 Regex pour les Symbols supportés par le GQS
    private static readonly Regex ValidGqsRegex = new(
        $"^[{Regex.Escape(new string(Symbols.Keys.ToArray()))}]+$",
        RegexOptions.Compiled
    );

    // Utilisation d'un Result pour exprimer que la méthode peut échouer
    // https://github.com/vkhorikov/CSharpFunctionalExtensions
    public static Result<int> ToDecimal(this string input) => ParseToDecimal(input);

    private static Result<int> ParseToDecimal(string input)
        // Valide que l'input ne contient que des caractères autorisés sur base de la Map  
        => ValidGqsRegex.IsMatch(input)
            // Si ok on parse de manière Safe
            ? ParseSafely(input)
            // Sinon on retourne une erreur
            : Result.Failure<int>(input);

    private static int ParseSafely(string input)
        => input.Reverse()
            .Select((c, index) => Symbols[c] * (int) Math.Pow(5, index))
            .Sum();
}