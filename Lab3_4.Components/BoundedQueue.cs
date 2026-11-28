namespace Lab3_4.Components;

/// <summary>
/// Компонент багаторазового використання — черга з обмеженою ємністю (кільцевий буфер).
/// Операції: ініціалізація, розміщення (Enqueue) та видалення (Dequeue) даних.
/// Подія Overflow генерується при спробі додати елемент у заповнену чергу.
/// </summary>
public class BoundedQueue<T>
{
    private readonly T[] _buffer;
    private int _head; // індекс першого елемента
    private int _tail; // індекс, куди буде записано наступний елемент

    public BoundedQueue(int capacity)
    {
        if (capacity <= 0)
            throw new ArgumentOutOfRangeException(nameof(capacity), "Ємність черги має бути додатною.");

        _buffer = new T[capacity];
    }

    /// <summary>Подія «Переповнення черги» зі стандартною сигнатурою .NET (object sender, TEventArgs e).</summary>
    public event EventHandler<QueueOverflowEventArgs<T>> Overflow;

    public int Capacity => _buffer.Length;
    public int Count { get; private set; }
    public bool IsEmpty => Count == 0;
    public bool IsFull => Count == Capacity;

    /// <summary>
    /// Додає елемент. Якщо черга заповнена — генерує Overflow;
    /// елемент буде додано лише тоді, коли обробник дозволив витіснити найстаріший.
    /// </summary>
    /// <returns>true, якщо елемент додано.</returns>
    public bool Enqueue(T item)
    {
        if (IsFull)
        {
            var args = new QueueOverflowEventArgs<T>(item, Capacity);
            OnOverflow(args);

            if (!args.DropOldest)
                return false;

            Dequeue();
        }

        _buffer[_tail] = item;
        _tail = (_tail + 1) % Capacity;
        Count++;
        return true;
    }

    public T Dequeue()
    {
        if (IsEmpty)
            throw new InvalidOperationException("Черга порожня.");

        T item = _buffer[_head];
        _buffer[_head] = default;
        _head = (_head + 1) % Capacity;
        Count--;
        return item;
    }

    public T Peek() => IsEmpty ? throw new InvalidOperationException("Черга порожня.") : _buffer[_head];

    public void Clear()
    {
        Array.Clear(_buffer, 0, _buffer.Length);
        _head = _tail = 0;
        Count = 0;
    }

    public T[] ToArray()
    {
        var result = new T[Count];
        for (int i = 0; i < Count; i++)
            result[i] = _buffer[(_head + i) % Capacity];
        return result;
    }

    /// <summary>Метод, що генерує подію (protected virtual — нащадки можуть розширити).</summary>
    protected virtual void OnOverflow(QueueOverflowEventArgs<T> e) => Overflow?.Invoke(this, e);
}
