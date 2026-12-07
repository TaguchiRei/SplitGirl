using SplitGirl.Application;
using UnityEngine;
using UsefulToolkit.BlackBoard.BlackBoard;
using UsefulToolkit.Initialization;

namespace SplitGirl.Initialization
{
    public class PlayerInitializer : InitializerBase
    {
        [SerializeField] private int _defaultMode = 0;
        private PlayerMovementManager _playerMovementManager;

        private void Awake()
        {
            _playerMovementManager = new PlayerMovementManager();
        }

        public override void Initialize(IBlackBoard blackBoard)
        {
            if (!_playerMovementManager.Initialize(blackBoard, _defaultMode, gameObject.scene.buildIndex)) return;
            base.Initialize(blackBoard);
        }
    }
}