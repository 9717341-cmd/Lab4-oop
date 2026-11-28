namespace Lab3_4.Components;

/// <summary>
/// Аргумент події «Переповнення черги».
/// Передає обробнику інформацію про стан черги і елемент, який не вмістився.
/// Обробник може встановити DropOldest = true, щоб черга витіснила найстаріший елемент.
/// </summary>
public class QueueOverflowEventArgs<T> : EventArgs
{
    public QueueOverflowEventArgs(T rejectedItem, int capacity)
    {
        RejectedItem = rejectedItem;
        Capacity = capacity;
        OccurredAt = DateTime.Now;
    }

    public T RejectedItem { get; }
    public int Capacity { get; }
    public DateTime OccurredAt { get; }

    /// <summary>Рішення обробника: витіснити найстаріший елемент і все ж додати новий.</summary>
    public bool DropOldest { get; set; }
}
