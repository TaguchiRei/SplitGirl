using SplitGirl.Application.PlayerMove;
using SplitGirl.BlackBoard;
using UsefulToolkit.BlackBoard.BlackBoard;
using UsefulToolkit.BlackBoard.Logger;

namespace SplitGirl.Application
{
    public class PlayerMovementManager
    {
        private PlayerMoveState _moveState;

        /// <param name="blackBoard"></param>
        /// <param name="defaultMode"></param>
        /// <param name="ingameSceneId">インゲーム統括シーンのID</param>
        public bool Initialize(IBlackBoard blackBoard, int defaultMode, int ingameSceneId)
        {
            _moveState = new PlayerMoveState(defaultMode);
            if (!blackBoard.TryGetStateBoard(out PlayerBoard playerBoard))
            {
                UsefulLogger.LogError("Not fount player board", typeof(PlayerMovementManager));
                return false;
            }

            playerBoard.RegisterSceneState<IPlayerMoveState>(_moveState, ingameSceneId);
            
            return true;
        }

        public void OnMoveModeChange()
        {
            
        }
    }
}