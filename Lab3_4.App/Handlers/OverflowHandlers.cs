using Lab3_4.Components;

namespace Lab3_4.App.Handlers;

/// <summary>Повідомляє користувача про переповнення черги.</summary>
public sealed class OverflowNotifier
{
    /// <summary>Обробник зі стандартною сигнатурою: ініціатор події + аргумент.</summary>
    public void OnOverflow(object sender, QueueOverflowEventArgs<char> e)
    {
        var queue = (BoundedQueue<char>)sender;
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"  [{e.OccurredAt:HH:mm:ss}] Переповнення черги! Ємність {e.Capacity}, " +
                          $"у черзі {queue.Count}, не вмістився символ '{e.RejectedItem}'.");
        Console.ResetColor();
    }
}

/// <summary>Збирає статистику: скільки разів сталося переповнення і які символи відкинуто.</summary>
public sealed class OverflowStatistics
{
    private readonly List<char> _rejected = new();

    public int OverflowCount { get; private set; }
    public IReadOnlyList<char> Rejected => _rejected;

    public void OnOverflow(object sender, QueueOverflowEventArgs<char> e)
    {
        OverflowCount++;
        if (!e.DropOldest)
            _rejected.Add(e.RejectedItem);
    }
}

/// <summary>Політика «витісняти найстаріший»: обробник змінює аргумент події.</summary>
public sealed class DropOldestPolicy
{
    public void OnOverflow(object sender, QueueOverflowEventArgs<char> e) => e.DropOldest = true;
}
