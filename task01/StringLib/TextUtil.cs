using System.Globalization;
using System.Text;

namespace StringLib;

public static class TextUtil
{
    public static int CountCyrillicWords(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return 0;
        }

        int wordCount = 0;
        bool inCyrillicWord = false;

        for (int i = 0; i < text.Length; i++)
        {
            char currentChar = text[i];

            if (IsCyrillicWordCharacter(currentChar))
            {
                if (IsCyrillicLetter(currentChar) && !inCyrillicWord)
                {
                    inCyrillicWord = true;
                    wordCount++;
                }
            }
            else
            {
                inCyrillicWord = false;
            }
        }

        return wordCount;
    }

    private static bool IsCyrillicLetter(char c)
    {
        return (c >= 'А' && c <= 'Я') ||
               (c >= 'а' && c <= 'я') ||
               c == 'Ё' || c == 'ё';
    }

    private static bool IsCyrillicWordCharacter(char c)
    {
        return IsCyrillicLetter(c) || IsWordConnector(c);
    }

    private static bool IsWordConnector(char c)
    {
        return c == '\'' || c == '-';
    }
    public static string CapitalizeWords(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return text;
        }

        StringBuilder result = new StringBuilder(text.Length);
        bool wordStart = true;

        for (int i = 0; i < text.Length; i++)
        {
            char currentChar = text[i];

            if (IsWordCharacter(currentChar))
            {
                if (wordStart && char.IsLetter(currentChar))
                {
                    result.Append(char.ToUpper(currentChar, CultureInfo.InvariantCulture));
                    wordStart = false;
                }
                else
                {
                    result.Append(currentChar);
                }
            }
            else
            {
                result.Append(currentChar);
                wordStart = !IsWordConnector(currentChar) && char.IsLetter(currentChar) == false;
            }
        }

        return result.ToString();
    }

    private static bool IsWordCharacter(char c)
    {
        return char.IsLetter(c) || IsWordConnector(c);
    }
}