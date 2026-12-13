using System;

public class ReactiveProperty<T>
{
    private T _value;
    public T Value
    {
        get => _value;
        set
        {
            _value = value;
            _onValueChanged?.Invoke(value);
        }
    }

    private event Action<T> _onValueChanged;

    public ReactiveProperty(T value) => _value = value;

    public void AddListener(Action<T> action) => _onValueChanged += action;
    public void RemoveListener(Action<T> action) => _onValueChanged -= action;
    public void RemoveAllListener() => _onValueChanged = null;
}
