# Chapitre 14 - Une histoire de maintenabilité...
- Comprendre **précisément** les règles métiers
- Refactorer cette fonction afin de la rendre plus maintenable et plus performante
- Démontrer le gain en maintenabilité et en performance
- Garantir le même comportement fonctionnel

## Etape 1 - Se faire une idée du code
Avant de toucher quoi que ce soit, on va commencer par jeter un oeil à ce que les lutins ont fait...
On n'est pas déçu ici...

Il y a de nombreux `code smells` :

```csharp
public static class Sleigh
{
    // Nombre de validation pour être sûr que cela soit valide ou non
    private const int NUMBER_OF_VALIDATION = 10;

    // Complexité cyclomatique très élevée
    public static bool IsValidCode(string input)
    {
        // pourquoi cette boucle ?
        for (int validation = 0; validation < NUMBER_OF_VALIDATION; validation++)
        {
            if (input == null || string.IsNullOrWhiteSpace(input))
                return false;

            if (!input.StartsWith("ELF-"))
                return false;
            
            string[] parts = input.Split('-');
            if (parts.Length != 4)
                return false;

            // Redondance de validations
            string[] partsCheck = input.Split('-');
            if (partsCheck.Length != 4)
                return false;

            int digitSum = 0;

            // Code difficile à comprendre...
            for (int i = 1; i < parts.Length; i++)
            {
                // nommage approximatif
                string block = parts[i];

                if (i < 3 && block.Length != 4)
                    return false;

                if (i == 3 && block.Length != 5)
                    return false;

                char[] chars = block.ToCharArray();
                char[] chars2 = block.ToCharArray();

                for (int j = 0; j < chars.Length; j++)
                {
                    char c = chars[j];

                    // Lettres majuscules
                    if (j < 2)
                    {
                        if (!char.IsUpper(c))
                            return false;
                    }
                    // Chiffres
                    else if (j < 4)
                    {
                        if (!char.IsDigit(c))
                            return false;

                        digitSum += c - '0';
                    }
                    // Lettre de contrôle
                    else
                    {
                        bool valid = false;

                        // à rapprocher du code de validation de la clés
                        if (c == 'X' || c == 'Z')
                            valid = true;

                        if (!valid)
                            return false;
                    }
                }

                // pour quoi faire ?
                foreach (char c in block.ToCharArray())
                {
                    if (!char.IsLetterOrDigit(c))
                        return false;
                }
            }

            // Pourrait être simplifié
            char controlLetter = parts[3][4];
            bool shouldBeX = digitSum % 2 == 0;

            if (shouldBeX && controlLetter != 'X')
                return false;

            if (!shouldBeX && controlLetter != 'Z')
                return false;

            if (!input.Contains("-"))
                return false;
        }
        return true;
    }
}
```

On peut utiliser des linters afin d'avoir des métriques plus neutres.

Voici ce que dite `SonarQube` :
![SonarQube analysis](img/sonar.webp)

Et `CodeScene` :
![Codescene analysis](img/codescene.webp)

> La complexité cyclomatique les alerte immédiatement !!!

## Etape 2 - Poser des tests
Avant de faire quoi que ce soit il convient de valider que le comportement actuel est bien celui attendu en posant un test.
Cela tombe bien les lutins nous ont mis à disposition de la donnée :

```csharp
[Fact]
public void Validate_1_Million_Codes()
    => Assert.Equal(499_718,
        ReadLines("codes")
            .Select(Sleigh.IsValidCode)
            .Count(isValid => isValid)
    );
```

Ce test nous donne une idée du temps de traitement d'1 million de codes (3 sec 104) :
![run-1Million-codes.webp](img/run-1Million-codes.webp)

## Etape 3 - Benchmark
Afin de démontrer qu'on aura amené un gain en matière de performance à `Santa` et aux `lutins`, on peut créer un `Benchmark`.

En `.NET` on peut utiliser [`BenchmarkDotNet`](https://benchmarkdotnet.org/index.html) :

```csharp
[MarkdownExporterAttribute.Default]
[MemoryDiagnoser]
public class SleighBenchmarks
{
    private readonly HashSet<string> _codes =
    [
        "ELF-AB12-CD34-EF56Z",
        "ELF-ZZ99-AA00-BB11X",
        "ELF-AB09-AA10-BB87Z",
        "ELF-AB1-CD34-EF56X",
        "ELF-ab12-CD34-EF56X",
        "ELF-AB12-CD34-EF56Y",
        "ELF-AB12-CD34"
    ];

    [Benchmark]
    public void ElfVersion() => _codes.ToList().ForEach(code => Sleigh.IsValidCode(code));
    
    [Benchmark]
    public void ElfVersion_With_1_Million_Codes() => One_Million_Codes().ForEach(x => Sleigh.IsValidCode(x));

    private static List<string> One_Million_Codes() => ReadLines("codes").ToList();
}

BenchmarkRunner.Run<SleighBenchmarks>();
```

Cela nous permet de sortir les metrics suivantes avec l'implémentation courante :

```
Method                           Mean         Allocated
ElfVersion                          0.0126 ms  21.58 KB
ElfVersion_With_1_Million_Codes  2,074.97 ms    3.36 GB
```

## Etape 4 - Implémenter une nouvelle version
🔴 J'utilise un test pour guider l'implémentation d'une nouvelle version :

```csharp
[Fact]
public void Validate_1_Million_Codes_With_V2()
    => Assert.Equal(499_718,
        ReadLines("codes")
            .Select(SleighV2.IsValidCode)
            .Count(isValid => isValid)
    );
```

🟢🔵 Après plusieurs itérations voici à quoi ressemble mon code :

```csharp
public static partial class SleighV2
{
    public static bool IsValidCode(string input)
        => ValidateSyntax(input) && ValidateKeySafely(input);

    private static bool ValidateSyntax(string input)
        => SleighValidationRegex().IsMatch(input);
    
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
```

Ici, je valide syntaxiquement l'expression en entrée avec 1 `Regex` puis je valide la clé.
Plus d'informations sur cette regex [ici](https://regexper.com/#%5EELF-%28%3F%3A%5BA-Z%5D%7B2%7D%5B0-9%5D%7B2%7D-%29%7B2%7D%5BA-Z%5D%7B2%7D%5B0-9%5D%7B2%7D%5BXZ%5D%24) :

![regex.webp](img/regex.webp)

Mon `IDE` ne me crie plus dessus et la complexité est largement redescendue :

![no-cc.webp](img/no-cc.webp)

> L'utilisation des termes utilisés par les lutins (Ubiquitous Language) rend le code plus facilement compréhensible également.

## Etape 5 - Benchmarker la nouvelle solution
On ajoute cette version au `Benchmark` comme suit :

```csharp
[MarkdownExporterAttribute.Default]
[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
public class SleighBenchmarks
{
    private readonly HashSet<string> _codes =
    [
        "ELF-AB12-CD34-EF56Z",
        "ELF-ZZ99-AA00-BB11X",
        "ELF-AB09-AA10-BB87Z",
        "ELF-AB1-CD34-EF56X",
        "ELF-ab12-CD34-EF56X",
        "ELF-AB12-CD34-EF56Y",
        "ELF-AB12-CD34"
    ];

    [Benchmark(Baseline = true), BenchmarkCategory("7 codes")]
    public void ElfVersion() => _codes.ToList().ForEach(code => Sleigh.IsValidCode(code));

    [Benchmark, BenchmarkCategory("7 codes")]
    public void HumanVersion() => _codes.ToList().ForEach(code => SleighV2.IsValidCode(code));

    [Benchmark(Baseline = true), BenchmarkCategory("1 million codes")]
    public void ElfVersion_With_1_Million_Codes() => One_Million_Codes().ForEach(x => Sleigh.IsValidCode(x));

    [Benchmark, BenchmarkCategory("1 million codes")]
    public void HumanVersion_With_1_Million_Codes() => One_Million_Codes().ForEach(x => SleighV2.IsValidCode(x));

    private static List<string> One_Million_Codes() => ReadLines("codes").ToList();
}
```

On finit par obtenir ce résultat :

```
Method                             Mean         Ratio  Allocated
ElfVersion                            0.0126 ms  1.00   21.58 KB
HumanVersion                          0.0007 ms  0.05     376 B

ElfVersion_With_1_Million_Codes    2,074.97 ms  1.00     3.36 GB
HumanVersion_With_1_Million_Codes    248.13 ms  0.12   115.93 MB
```

En l'analysant, on peut dire qu'en moyenne le nouvel algorithme est `19,3` fois plus rapide sur le benchmark simple.
Il l'est `8,4` fois plus rapide pour 1 million de codes, tout en allouant environ `30` fois moins de mémoire (`3.36 GB` contre `115.93 MB`).

> Le facteur diminue quand le volume augmente, ce qui est normal (coûts fixes, cache, GC, etc.)

## Etape 6 - Une 3ème version avec `Span`
On ajoute une version `SleighV3` qui travaille sur un `ReadOnlySpan<char>` (aucune `Regex`, aucune allocation intermédiaire) et on l'ajoute au `Benchmark` :

```
Method                            Mean         Ratio  Allocated
ElfVersion                           0.0126 ms  1.00   21.58 KB
RegexVersion                         0.0007 ms  0.05     376 B
SpanVersion                          0.0001 ms  0.01     112 B

ElfVersion_With_1_Million_Codes   2,074.97 ms  1.00     3.36 GB
Regex_With_1_Million_Codes          248.13 ms  0.12   115.93 MB
SpanVersion_With_1_Million_Codes    151.30 ms  0.07    73.99 MB
```

La version `Span` est `104,9` fois plus rapide que la version des lutins sur le benchmark simple et `5,4` fois plus rapide que la version `Regex`.
Sur 1 million de codes, elle est `13,7` fois plus rapide que la version des lutins et `1,6` fois plus rapide que la version `Regex`.

> Les `73.99 MB` alloués sur 1 million de codes viennent de la lecture du fichier (`ReadLines` + `List<string>`), pas de la validation elle-même.

J'espère que ce travail convaincra le père Noël et les lutins 🎅