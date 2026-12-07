using System;
using SplitGirl.BlackBoard;
using UnityEngine;
using UsefulToolkit.BlackBoard.BlackBoard;

namespace SplitGirl.Application.PlayerMove
{
    [RegisterBoard(typeof(PlayerBoard))]
    public class PlayerMoveState : SceneStateBase, IPlayerMoveState
    {
        public int MoveMode => _moveMode;
        public Vector2 InputVector => _inputVector;

        private readonly ActionEntryList<int> _moveModeActions = new();
        private readonly ActionEntryList<Vector2> _inputVectorActions = new();

        private int _moveMode;
        private Vector2 _inputVector;

        public PlayerMoveState(int moveMode)
        {
            _moveMode = moveMode;
            _inputVector = Vector2.zero;
        }

        public IDisposable OnChangeMoveMode(ActionEntry<int> action)
        {
            return _moveModeActions.Register(action, "OnChangeMoveMode");
        }

        public IDisposable OnChangeInputVector(ActionEntry<Vector2> action)
        {
            return _inputVectorActions.Register(action, "OnChangeInputVector");
        }

        /// <summary>
        /// MoveModeを変更し、通知する
        /// </summary>
        /// <param name="moveMode"></param>
        public void ChangeMoveMode(int moveMode)
        {
            _moveMode = moveMode;
            _moveModeActions.Invoke(moveMode);
        }

        /// <summary>
        /// InputVectorを変更し、通知する
        /// </summary>
        /// <param name="inputVector"></param>
        public void ChangeInputVector(Vector2 inputVector)
        {
            _inputVector = inputVector;
            _inputVectorActions.Invoke(inputVector);
        }

        public override string GetLog()
        {
            return $"MoveMode: {_moveMode}  MoveVector: {_inputVector}";
        }
    }
}