namespace Task3;

public class MyList<T>
{
    private T[] _buffer;
    private int _size;
    private int _capacity;

    public MyList() : this(4)
    {
    }

    public MyList(int cap)
    {
        if (cap < 0)
            throw new ArgumentOutOfRangeException(nameof(cap), "Размер буфера не может быть отрицательным");

        _buffer = new T[cap];
        _capacity = cap;
        _size = 0;
    }

    public int Size
    {
        get { return _size; }
    }

    public int Capacity
    {
        get { return _capacity; }
        set
        {
            if (value < _size)
                throw new ArgumentOutOfRangeException(nameof(value), "Размер буфера не может быть меньше количества элементов");

            if (value == _capacity)
                return;

            T[] newBuffer = new T[value];

            for (int i = 0; i < _size; i++)
                newBuffer[i] = _buffer[i];

            _buffer = newBuffer;
            _capacity = value;
        }
    }

    public void Add(T el)
    {
        if (_size == _capacity)
        {
            if (_capacity == 0)
                Capacity = 4;
            else
                Capacity = checked(_capacity * 2);
        }

        _buffer[_size] = el;
        _size++;
    }

    public void Erase(int idx)
    {
        if (idx < 0 || idx >= _size)
            throw new ArgumentOutOfRangeException(nameof(idx), "Неверный индекс");

        for (int i = idx; i < _size - 1; i++)
            _buffer[i] = _buffer[i + 1];

        _size--;
        _buffer[_size] = default;
    }

    public T this[int idx]
    {
        get
        {
            if (idx < 0 || idx >= _size)
                throw new ArgumentOutOfRangeException(nameof(idx), "Неверный индекс");

            return _buffer[idx];
        }
        set
        {
            if (idx < 0 || idx >= _size)
                throw new ArgumentOutOfRangeException(nameof(idx), "Неверный индекс");

            _buffer[idx] = value;
        }
    }
}
