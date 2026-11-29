using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using TMPro;
using UnityEngine;

namespace MobileGameProject.DragRacer
{
    [System.Serializable]
    public class LeaderboardEntry
    {
        public bool hasRecord = false;
        public string name = string.Empty;
        public TimeSpan time = new TimeSpan();
    }

    [System.Serializable]
    public class LeaderboardData
    {
        public LeaderboardEntry[] entries = new LeaderboardEntry[10];

        public LeaderboardData()
        {
            for (int i = 0; i < entries.Length; i++)
                entries[i] = new LeaderboardEntry();
        }
    }
    
    public class LeaderboardManager : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _text; 
        
        private Stopwatch _stopwatch;
        public Stopwatch Stopwatch => _stopwatch;

        private LeaderboardData _data;
        private string _directoryPath;
        private string _fileName = "leaderboard.json";


        public void Awake()
        {
            _directoryPath = Path.Combine(Application.persistentDataPath, "DR");
            Directory.CreateDirectory(_directoryPath);
            Load();
            _stopwatch = new Stopwatch();
        }

        private void Load()
        {
            var filePath = Path.Combine(_directoryPath, _fileName);
            _data = File.Exists(filePath) 
                ? JsonUtility.FromJson<LeaderboardData>(File.ReadAllText(filePath))
                : new LeaderboardData();
        }

        public void StartWatch()
        {
            _stopwatch.Restart();
        }

        public void StopWatch()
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
        
        public void Save()
        {
            var filePath = Path.Combine(_directoryPath, _fileName);
            string json = JsonUtility.ToJson(_data, true);
            File.WriteAllText(filePath, json);
        }

        public bool IsCurrentTimePlaced() => IsTimePlaced(_stopwatch.Elapsed);

        public bool IsTimePlaced(TimeSpan time)
        {
            var records = _data.entries.Where(x => x.hasRecord).ToArray();

            if (records.Length < 10)
                return true;

            return records.Any(x => x.time > time);
        }
    }
}