using System.Text;
using Lab3_4.App.Delegates;
using Lab3_4.App.Handlers;
using Lab3_4.Components;

namespace Lab3_4.App;

public static class Program
{
    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        Title("1. Делегат: сортування масиву символів за спаданням");
        SortingDemo.Run();

        Title("2-3. Компонент BoundedQueue<char> і подія «Переповнення черги»");
        RunQueueDemo();
    }

    private static void RunQueueDemo()
    {
        var queue = new BoundedQueue<char>(capacity: 5);
        var notifier = new OverflowNotifier();
        var statistics = new OverflowStatistics();
        var dropOldest = new DropOldestPolicy();

        // Підписка на подію (два обробники — мультиадресна подія)
        queue.Overflow += notifier.OnOverflow;
        queue.Overflow += statistics.OnOverflow;

        Console.WriteLine("Режим 1: нові символи відкидаються, якщо черга заповнена");
        EnqueueText(queue, "QUEUE+OVER");
        Console.WriteLine($"Черга: {new string(queue.ToArray())}; відкинуто: {string.Join(", ", statistics.Rejected)}");

        Console.WriteLine($"\nDequeue -> '{queue.Dequeue()}', Dequeue -> '{queue.Dequeue()}', у черзі {queue.Count}");

        // Обробники викликаються в порядку підписки, тому DropOldestPolicy підписуємо першим —
        // тоді наступні обробники вже бачать DropOldest = true
        queue.Overflow -= notifier.OnOverflow;
        queue.Overflow -= statistics.OnOverflow;
        queue.Overflow += dropOldest.OnOverflow;
        queue.Overflow += notifier.OnOverflow;
        queue.Overflow += statistics.OnOverflow;

        Console.WriteLine("\nРежим 2: обробник DropOldestPolicy витісняє найстаріший символ");
        EnqueueText(queue, "FLOW!");
        Console.WriteLine($"Черга: {new string(queue.ToArray())}");

        // Дані з черги — у масив, який сортуємо делегатом із завдання 1
        char[] items = queue.ToArray();
        SortingDemo.LambdaSorter(items);
        Console.WriteLine($"Вміст черги, відсортований за спаданням: {new string(items)}");

        // Обробник-лямбда та відписка
        EventHandler<QueueOverflowEventArgs<char>> lambdaHandler =
            (sender, e) => Console.WriteLine($"  (лямбда-обробник) '{e.RejectedItem}' від {sender.GetType().Name}");
        queue.Overflow += lambdaHandler;
        queue.Enqueue('#');
        queue.Overflow -= lambdaHandler;

        Console.WriteLine($"\nУсього переповнень: {statistics.OverflowCount}");
    }

    private static void EnqueueText(BoundedQueue<char> queue, string text)
    {
        foreach (char symbol in text)
        {
            bool added = queue.Enqueue(symbol);
            Console.WriteLine($"Enqueue('{symbol}') -> {(added ? "додано" : "відкинуто")}, у черзі {queue.Count}/{queue.Capacity}");
        }
    }

    private static void Title(string text)
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"===== {text} =====");
        Console.ResetColor();
    }
}
