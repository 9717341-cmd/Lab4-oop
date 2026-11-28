namespace Lab3_4.App.Delegates;

/// <summary>Делегат для методу, що впорядковує масив символів «на місці».</summary>
public delegate void CharArraySorter(char[] array);

/// <summary>
/// Завдання 1 (варіант 4): сортування одновимірного масиву символів за спаданням
/// через делегат — анонімним методом і лямбда-виразом.
/// </summary>
public static class SortingDemo
{
    /// <summary>Анонімний метод: сортування вставками за спаданням.</summary>
    public static readonly CharArraySorter AnonymousSorter = delegate (char[] array)
    {
        for (int i = 1; i < array.Length; i++)
        {
            char current = array[i];
            int j = i - 1;
            while (j >= 0 && array[j] < current)
            {
                array[j + 1] = array[j];
                j--;
            }

            array[j + 1] = current;
        }
    };

    /// <summary>Лямбда-вираз: Array.Sort з компаратором у зворотному порядку.</summary>
    public static readonly CharArraySorter LambdaSorter = array => Array.Sort(array, (a, b) => b.CompareTo(a));

    public static void Run()
    {
        char[] source = "delegates and lambdas".Replace(" ", "").ToCharArray();
        Console.WriteLine($"Вихідний масив:       {new string(source)}");

        char[] first = (char[])source.Clone();
        AnonymousSorter(first);
        Console.WriteLine($"Анонімний метод:      {new string(first)}");

        char[] second = (char[])source.Clone();
        LambdaSorter.Invoke(second);
        Console.WriteLine($"Лямбда-вираз:         {new string(second)}");

        // Мультиадресний делегат: обидва методи викликаються по черзі
        CharArraySorter both = AnonymousSorter;
        both += LambdaSorter;
        char[] third = (char[])source.Clone();
        both(third);
        Console.WriteLine($"Мультиадресний ({both.GetInvocationList().Length}): {new string(third)}");
    }
}
