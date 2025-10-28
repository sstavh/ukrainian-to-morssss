using System;
using System.Collections.Generic;
using System.Text;

class MorseTranslator
{
    static Dictionary<string, char> morseToUkrainian = new Dictionary<string, char>
    {
        { ".-", 'А' }, { "-...", 'Б' }, { ".--", 'В' }, { "--.", 'Г' }, { "-..", 'Д' },
        { ".", 'Е' }, { "...-", 'Ж' }, { "--..", 'З' }, { "..", 'І' }, { ".---", 'Й' },
        { "-.-", 'К' }, { ".-..", 'Л' }, { "--", 'М' }, { "-.", 'Н' }, { "---", 'О' },
        { ".--.", 'П' }, { ".-.", 'Р' }, { "...", 'С' }, { "-", 'Т' }, { "..-", 'У' },
        { "..-.", 'Ф' }, { "....", 'Х' }, { "-.-.", 'Ц' }, { "---.", 'Ч' }, { "----", 'Ш' },
        { "--.-", 'Щ' }, { "-.--", 'Ї' }, { "-..-", 'Ь' }, { "..-..", 'Є' }, { ".--.-", 'Ї' },
        { ".-.-", 'Ґ' }, { "-----", '0' }, { ".----", '1' }, { "..---", '2' }, { "...--", '3' },
        { "....-", '4' }, { ".....", '5' }, { "-....", '6' }, { "--...", '7' }, { "---..", '8' },
        { "----.", '9' }
    };



    static Dictionary<char, string> ukrainianToMorse = new Dictionary<char, string>();


    static MorseTranslator()
    {
        foreach (var pair in morseToUkrainian)
        {
            ukrainianToMorse[pair.Value] = pair.Key;
        }
    }


    static string TranslateMorseToUkrainian(string morseCode)
    {
        string[] words = morseCode.Trim().Split("   ");
        StringBuilder translatedText = new StringBuilder();

        foreach (string word in words)
        {
            string[] letters = word.Split(' ');
            foreach (string letter in letters)
            {
                if (morseToUkrainian.TryGetValue(letter, out char value))
                    translatedText.Append(value);
                else
                    translatedText.Append('?'); 
            }
            translatedText.Append(' '); 
        }

        return translatedText.ToString().Trim();
    }

    static string TranslateUkrainianToMorse(string text)
    {
        StringBuilder morseText = new StringBuilder();
        text = text.ToUpper().Trim(); 

        foreach (char letter in text)
        {
            if (letter == ' ') 
            {
                morseText.Append("   "); 
            }
            else if (ukrainianToMorse.TryGetValue(letter, out string value))
            {
                morseText.Append(value + " "); 
            }
            else
            {
                morseText.Append("? ");
            }
        }

        return morseText.ToString().Trim();
    }

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\nОберіть режим:\n1 - Морзе → Українська\n2 - Українська → Морзе\n0 - Вихід");
            string choice = Console.ReadLine();

            if (choice == "0") break;

            Console.WriteLine("\nВведіть текст:");
            string input = Console.ReadLine();

            string result = choice switch
            {
                "1" => TranslateMorseToUkrainian(input),
                "2" => TranslateUkrainianToMorse(input),
                _ => "Некоректний вибір!"
            };

            Console.WriteLine("\nРезультат:\n" + result);
        }
    }
}
