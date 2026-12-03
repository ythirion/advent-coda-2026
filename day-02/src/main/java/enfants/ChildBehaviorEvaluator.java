package enfants;


import java.util.HashSet;

import static java.util.Arrays.asList;

public final class ChildBehaviorEvaluator {
    public static final char POSITIVE_ATTITUDE = '+';
    public static final char NEGATIVE_ATTITUDE = '-';

    private static final HashSet<Character> validCharacters = new HashSet<>(asList(POSITIVE_ATTITUDE, NEGATIVE_ATTITUDE));

    private ChildBehaviorEvaluator() {
    }

    /**
     * Évalue si un enfant est "sage" ou "non".
     * <p>
     * Règle métier :
     * - La chaîne ne doit contenir que '+' ou '-'.
     * - Chaque '+' compte comme un point positif.
     * - Chaque '-' compte comme un point négatif.
     * - L'enfant est considéré "sage" si le nombre de '+' est supérieur strictement au nombre de '-'.
     *
     * @param report la chaîne à analyser
     * @return true si l'enfant est "sage", false sinon
     */
    public static boolean isAWellBehavedChild(String report) {
        return isValidReport(report)
                && isAWellBehavedChildSafely(report);
    }

    private static boolean isValidReport(String report) {
        return report != null
                && !report.isEmpty()
                && containsOnlyValidCharacter(report);
    }

    private static boolean containsOnlyValidCharacter(String report) {
        return report.chars()
                .allMatch(c -> validCharacters.contains((char) c));
    }

    private static boolean isAWellBehavedChildSafely(String report) {
        var plusCount = countPositiveAttitude(report);
        return plusCount > report.length() - plusCount;
    }

    private static long countPositiveAttitude(String report) {
        return report.chars()
                .filter(c -> c == POSITIVE_ATTITUDE)
                .count();
    }
}