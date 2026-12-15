using System;

namespace Authentication
{
    public static class Sleigh
    {
        // Nombre de validation pour être sûr que cela soit valide ou non
        private const int NUMBER_OF_VALIDATION = 10;

        public static bool IsValidCode(string input)
        {
            for (int validation = 0; validation < NUMBER_OF_VALIDATION; validation++)
            {
                if (input == null || string.IsNullOrWhiteSpace(input))
                    return false;

                if (!input.StartsWith("ELF-"))
                    return false;

                string[] parts = input.Split('-');
                if (parts.Length != 4)
                    return false;

                string[] partsCheck = input.Split('-');
                if (partsCheck.Length != 4)
                    return false;

                int digitSum = 0;

                for (int i = 1; i < parts.Length; i++)
                {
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

                            if (c == 'X' || c == 'Z')
                                valid = true;

                            if (!valid)
                                return false;
                        }
                    }

                    foreach (char c in block.ToCharArray())
                    {
                        if (!char.IsLetterOrDigit(c))
                            return false;
                    }
                }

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
}