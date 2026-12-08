using System.Collections.Generic;
using MobileGameProject.Framework;
using UnityEngine;

namespace MobileGameProject.Pinball
{
    public class PinballGame : AMicrogameBehaviour
    {
        [Header("Reference")]
        [SerializeField] private PinballController _pinballController;
        [SerializeField] private Transform _blockParent;
        [SerializeField] private int _startingLieves = 3;
        private Block[] _blocks;
        private List<Block> _blockList = new List<Block>();
        private int _livesLeft;

        public override void Begin(MicrogameSession session)
        {
            base.Begin(session);

            if (_blocks != null)
                foreach (var block in _blocks)
                    block.OnBallCollided.RemoveListener(BlockDestroyed);

            _blocks = _blockParent.GetComponentsInChildren<Block>();

            foreach (var block in _blocks)
                block.OnBallCollided.AddListener(BlockDestroyed);

            _blockList.Clear();
            _blockList.AddRange(_blocks);
            _livesLeft = _startingLieves;
        }

        public void RemoveLife()
        {
            _livesLeft--;
            
            if(_livesLeft == 0)
                Lose();
        }

        public void BlockDestroyed(Block block)
        {
            _blockList.Remove(block);
            if (_blockList.Count == 0)
                Win();
        }

    }
}