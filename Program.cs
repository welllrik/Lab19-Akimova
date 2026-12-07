Console.WriteLine(">>> Анализ строки <<<");
Console.WriteLine();

Console.Write("Введите строку: ");
string text = Console.ReadLine() ?? "";

Console.WriteLine();
Console.WriteLine($"Исходная строка: [{text}]");
Console.WriteLine($"Длина: {text.Length}");
Console.WriteLine($"Букв: {CountLetters(text)}");
Console.WriteLine($"Цифр: {CountDigits(text)}");
Console.WriteLine($"Пробелов: {CountCharacter(text, ' ')}");
Console.WriteLine($"Слов: {CountWords(text)}");
Console.WriteLine($"Гласных: {CountVowels(text)}");
Console.WriteLine($"Слова в обратном порядке: [{ReverseWords(text)}]");
Console.WriteLine();
Console.WriteLine($"Без пробелов по краям: [{text.Trim()}]");
Console.WriteLine($"Верхний регистр: [{text.ToUpper()}]");
Console.WriteLine($"Замена пробелов: [{text.Replace(' ', '_')}]");

Console.Write("Введите один символ для поиска: ");
string symbolInput = Console.ReadLine() ?? "";
char target = symbolInput.Length > 0 ? symbolInput[0] : '\0';

if (FindCharacterIndex(text, target) == -1)
{
    Console.WriteLine("Символ не найден");
}
else
{
    Console.WriteLine($"Первый индекс: {FindCharacterIndex(text, target)}");
}

int CountCharacter(string text, char target)
{
    int count = 0;

    foreach (char symbol in text)
    {
        if (symbol == target)
        {
            count++;
        }
    }

    return count;
}

int CountDigits(string text)
{
    int count = 0;

    foreach (char symbol in text)
    {
        if (char.IsDigit(symbol))
        {
            count++;
        }
    }

    return count;
}

int CountLetters(string text)
{
    int count = 0;

    foreach (char symbol in text)
    {
        if (char.IsLetter(symbol))
        {
            count++;
        }
    }

    return count;
}

int FindCharacterIndex(string text, char target)
{
    for (int i = 0; i < text.Length; i++)
    {
        if (text[i] == target)
        {
            return i;
        }
    }

    return -1;
}

int CountWords(string text)
{
    string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    return words.Length;
}

int CountVowels(string text)
{
    string vowels = "аеёиоуыэюяАЕЁИОУЫЭЮЯ";
    int count = 0;

    foreach (char symbol in text)
    {
        if (vowels.Contains(symbol))
        {
            count++;
        }
    }

    return count;
}

string ReverseWords(string text)
{
    string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    string result = "";

    for (int i = words.Length - 1; i >= 0; i--)
    {
        result += words[i];

        if (i > 0)
        {
            result += " ";
        }
    }

    return result;
}
