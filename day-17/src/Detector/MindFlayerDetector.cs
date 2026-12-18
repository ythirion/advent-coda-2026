using System.Text.RegularExpressions;

namespace Detector;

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