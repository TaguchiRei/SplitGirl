using System;
using System.Collections.Generic;

public class BlackBoard
{
    private static BlackBoard _instance;
    private Dictionary<Type, IState> _states = new();

    public static bool RegisterState<T>(T state) where T : IState
    {
        if (_instance != null || !_instance._states.ContainsKey(typeof(T)))
        {
            _instance._states[typeof(T)] = state;
            return true;
        }

        return false;
    }

    public static bool TryGetState<T>(out T state) where T : class, IState
    {
        if (_instance != null && _instance._states.TryGetValue(typeof(T), out var value))
        {
            state = (T)value;
            return true;
        }

        state = null;
        return false;
    }
}