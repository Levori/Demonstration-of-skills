using System;

public sealed class ObservableState<T>
{
    private T _value;
    private bool _hasValue;
    private Action<T> _listeners;

    public T Value => _value;
    public bool HasValue => _hasValue;

    public event Action<T> OnChanged
    {
        add
        {
            _listeners += value;

            if (_hasValue)
                value?.Invoke(_value);
        }
        remove => _listeners -= value;
    }

    public void SetValue(T value)
    {
        _value = value;
        _hasValue = true;

        _listeners?.Invoke(_value);
    }
}