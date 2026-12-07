using System;
using UnityEngine;
using UsefulToolkit.BlackBoard.BlackBoard;

public interface IPlayerMoveState : IStateGetter
{
    /// <summary> どの世界を移動させるか </summary>
    public int MoveMode { get; }

    /// <summary> 入力された方向ベクトル </summary>
    public Vector2 InputVector { get; }

    /// <summary>
    /// MoveModeが変更されたときに通知する
    /// </summary>
    /// <param name="action"></param>
    /// <returns></returns>
    public IDisposable OnChangeMoveMode(ActionEntry<int> action);

    /// <summary>
    /// 入力方向が変更されたときに通知する
    /// </summary>
    /// <param name="action"></param>
    /// <returns></returns>
    public IDisposable OnChangeInputVector(ActionEntry<Vector2> action);
}

public enum InputMode
{
    Started,
    Performed,
    Canceled,
}