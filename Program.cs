

List<string> words =
[
    "Teymur","Aliyev","Baku2026","Step","Neapol 1234","Mall"
];

Console.WriteLine("Строки длиннее 5 символов:");
Print(Filter(words, LongerThan5));

Console.WriteLine();

Console.WriteLine("Строки, начинающиеся с буквы A:");
Print(Filter(words, StartsWithA));

Console.WriteLine();

Console.WriteLine("Строки, содержащие цифры:");
Print(Filter(words, HasDigit));

Console.WriteLine();

Console.WriteLine("Строки, содержащие пробел:");
Print(Filter(words, HasSpace));



List<string> Filter(List<string> list, StringFilter filter)
{
    List<string> tmp = [];

    foreach (var item in list)
    {
        if (filter(item))
            tmp.Add(item);
    }

    return tmp;
}

void Print(List<string> list)
{
    foreach (var item in list)
    {
        Console.WriteLine(item);
    }
}

bool LongerThan5(string text)
    => text.Length > 5;

bool StartsWithA(string text)
    => text.StartsWith("A");

bool HasSpace(string text)
    => text.Contains(" ");

bool HasDigit(string text)
{
    foreach (char item in text)
    {
        if (char.IsDigit(item))
            return true;
    }

    return false;
}

public delegate bool StringFilter(string text);