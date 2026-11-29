using System;
using System.Diagnostics;
using System.IO;
using TMPro;
using UnityEngine;

namespace MobileGameProject.DragRacer
{
    public class LeaderboardManager : MonoBehaviour
    {
        private Stopwatch _stopwatch;
        public Stopwatch Stopwatch => _stopwatch;

        private string _directoryPath;
        private string _fileName = "leaderboard.json";

        [SerializeField] private TextMeshProUGUI _text; 

        public void Awake()
        {
            _directoryPath = Path.Combine(Application.persistentDataPath, "\\NZMGP\\DR\\");
            _stopwatch = new Stopwatch();
        }
        
        public void StartRace() => _stopwatch.Restart();
        
        public void StopRace()
        {
            _stopwatch.Stop();
            UpdateText();
        }

        public void Update()
        {
            if (_stopwatch.IsRunning)
                UpdateText();
        }

        public void UpdateText() => _text.text = _stopwatch.Elapsed.ToString(@"hh\:mm\:ss\.fff");
    }
}