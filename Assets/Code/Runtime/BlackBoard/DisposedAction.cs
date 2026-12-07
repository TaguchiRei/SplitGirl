using System;

/// <summary>
/// Disposeを呼び出すとActionを実行する。
/// Action内にDisposeを呼び出したときに登録を解除するメソッドを入れるなどの用途で利用する。
/// </summary>
public class DisposeAction : IDisposable
{
    private Action _action;

    public DisposeAction(Action action)
    {
        _action = action;
    }

    public void Dispose()
    {
        _action();
        _action = null;
    }
}