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
            _leaderboardManager.StartRace();
        }

        public override void EndGame()
        {
            if (true)
                Win();
            else
                Lose();
        }
    }
}