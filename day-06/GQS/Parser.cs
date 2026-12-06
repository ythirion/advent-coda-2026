using System.Text;
using CSharpFunctionalExtensions;

namespace GQS;

public static class Parser
{
    public static string ParseFile(string filePath)
        => ReportFor(
            File.ReadAllLines(filePath)
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .Select(line => line.ToDecimal())
                .ToArray()
        );

    private static string ReportFor(Result<int>[] results)
        // Crée le rapport lisible pour les lutins
        => $"✅ Moyenne des GQS valides :{AverageFor(results):0.##}"
           + Environment.NewLine
           + ErrorReportFor(results);

    private static double AverageFor(Result<int>[] results)
        => results.Where(r => r.IsSuccess)
            .Select(result => result.Value)
            .Average();

    private static string ErrorReportFor(Result<int>[] results)
        // Génère le rapport d'erreur s'il y en a
        => results.Any(line => line.IsFailure)
            ? ErrorLinesFor(results)
            : string.Empty;

    private static string ErrorLinesFor(Result<int>[] results)
        => new StringBuilder()
            .AppendLine(NumberOfLinesToFix(results))
            .AppendJoin(Environment.NewLine, ToErrorLines(results))
            .ToString();

    private static string NumberOfLinesToFix(Result<int>[] results)
        => $"{results.Count(l => l.IsFailure)} lignes à corriger :";

    private static IEnumerable<string> ToErrorLines(Result<int>[] results)
        => results.MapIfIndexed(
            r => r.IsFailure,
            (result, index) => $"  Ligne {index + 1} : {result.Error}"
        );
}