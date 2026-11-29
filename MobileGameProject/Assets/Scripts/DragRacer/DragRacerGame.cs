using MobileGameProject.Framework;
using UnityEngine;

namespace MobileGameProject.DragRacer
{
    public class DragRacerGame : AMicrogameBehaviour
    {
        [Header("Scene Game Objects")] [SerializeField]
        private Vehicle _vehicle;

        [SerializeField] private LeaderboardManager _leaderboardManager;

        public Vehicle Vehicle => _vehicle;

        public override void Begin(MicrogameSession session)
        {
            base.Begin(session);
            _leaderboardManager.StartWatch();
        }

        public override void EndGame()
        {
            _leaderboardManager.StopWatch();
            _leaderboardManager.UpdateLeaderboardDisplay();
            if (_leaderboardManager.IsCurrentTimePlaced())
            {
                _leaderboardManager.ShowWinNameEntry();
                Win();
            }
            else
                Lose();
        }
    }
}