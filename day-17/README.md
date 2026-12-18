# Chapitre 17 - Le signal sous la tempête
## Étape 1 - Récolter le coverage
J'utilise la version `c#` des sources pour aujourd'hui.

Pour le récolter, on peut utiliser l'intégration présente dans notre environnement ou en ligne de commande.

### [dotCover](https://www.jetbrains.com/dotcover/)
On est bien à `100%` de code coverage d'après `dotCover` :
![dotcover-coverage.webp](img/dotcover-coverage.webp)

### En ligne de commande
On va utiliser `ReportGenerator` documenté [ici](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-code-coverage?tabs=linux)

Pour cel, on va lancer les commandes suivantes :

```shell
# Install en global l'outil reportgenerator
dotnet tool install -g dotnet-reportgenerator-globaltool
# A lancer dans le répertoire du projet de tests
# Génère le rapport de tests au format xml-cobertura
dotnet test Detector.Tests.csproj --collect:"XPlat Code Coverage" --results-directory ./TestResults
# Génère 1 rapport html lisible
reportgenerator -reports:"./TestResults/**/coverage.cobertura.xml" -targetdir:"./CoverageReport" -reporttypes:Html
```

Même résultat ici (Line et Branch coverages à 100%)
![reportgenerator-coverage.webp](img/reportgenerator-coverage.webp)

## Étape 2 - Mutation Testing
On va utiliser un outil automatisé afin de générer et calculer un score de `mutation`.
Pour cela, on va installer [stryker](https://stryker-mutator.io/docs/stryker-net/introduction/) :

```shell
dotnet tool install -g dotnet-stryker
# Lancement de l'analyse
dotnet stryker -o
```

Voici ce qu'il se passe au lancement de cette commande :

![stryker-run.webp](img/stryker-run.webp)

Et voici le rapport :
- Le résultat n'est pas à `100%`
- Le `mutation score` est à `85.71%`

![mutation-score.webp](img/mutation-score.webp)

On peut analyser les mutations via le rapport détaillé par classe :
![example.webp](img/example.webp)

Ici le rapport nous explique que le mutant suivant a été injecté et n'a été détecté par aucun test :

```csharp
if (energy >= 100)
{
    return true;
}
```

L'ensemble des mutateurs disponibles dans `stryker` sont disponibles [ici](https://stryker-mutator.io/docs/mutation-testing-elements/supported-mutators/).

## Étape 3 - Tuer tous les mutants
Avant de tuer les mutants, je commence par refactorer les tests via l'utilisation de `tests paramétrisés` afin de supprimer la duplication de code :

```csharp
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
public void Should_Detect_Signal(string? signal, bool expectedResult)
    => Check.That(_detector.IsMindFlayerSignal(signal))
        .Is(expectedResult);
```

Pour tuer ce mutant, nous allons améliorer nos cas de test afin que le cas limite `100` soit couvert.
Nous allons ajouter un `signal` qui colle `UD-ZZZSBA` dans les tests.

```csharp
[InlineData("UD-ZZZSBA", false)]
```

En ajoutant ce cas de tests, on arrive à faire grimper le `mutation score` à : `91.84%`
En identifiant et couvrant les cas à la marge, on obtient `100%`.
On peut refactorer le code sans souci désormais :

```csharp
public static class MindFlayerDetector
{
    public static bool IsMindFlayerSignal(this string? signal)
        => !string.IsNullOrWhiteSpace(signal)
           && IsValidSignal(signal)
           && IsMindFlayerSignalSafely(signal);

    private static bool IsMindFlayerSignalSafely(string signal)
        => EnergyIn(signal) switch
        {
            > 100 => true,
            < 0 => false,
            _ => HasAlphaAndDigit(signal)
                ? IsEnergyEven(signal)
                : IsDigitWithHighEnergy(signal)
        };

    private static bool IsValidSignal(string signal)
        => Regex.IsMatch(signal, "^UD-[A-Z0-9#!]{6,}$");

    private static int EnergyIn(string signal) => signal[3..].Sum(ToEnergy);

    private static int ToEnergy(char c) => c switch
    {
        _ when char.IsUpper(c) => c - 'A' + 1,
        _ when char.IsDigit(c) => c - '0',
        '#' => 10,
        '!' => -5,
        _ => 0
    };

    private static bool HasAlpha(string signal) => signal[3..].Any(char.IsUpper);
    private static bool HasDigit(string signal) => signal[3..].Any(char.IsDigit);
    private static bool HasAlphaAndDigit(string signal) => HasAlpha(signal) && HasDigit(signal);
    private static bool IsEnergyEven(string signal) => EnergyIn(signal) % 2 == 0;
    private static bool IsDigitWithHighEnergy(string signal) => HasDigit(signal) && EnergyIn(signal) > 21;
}
```