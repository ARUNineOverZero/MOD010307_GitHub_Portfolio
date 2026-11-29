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
        public long timeTicks;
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
        [Header("Scene Reference")]
        [SerializeField] private TextMeshProUGUI _text; 
        [SerializeField] private TextMeshProUGUI _winTimeText; 
        [SerializeField] private TextMeshProUGUI _leaderBoardLeft; 
        [SerializeField] private TextMeshProUGUI _leaderBoardRight; 
        [SerializeField] private GameObject _winNameEntry; 
        [SerializeField] private TMP_InputField _leaderBoardInput; 
        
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

            foreach (var entry in _data.entries)
                entry.time = new TimeSpan(entry.timeTicks);
        }

        public void StartWatch()
        {
            _stopwatch.Restart();
            var entries = _data.entries.Where(x => x.hasRecord).ToArray();
            if (entries.Length > 0)
            {
                var slowestEntry = entries
                    .OrderByDescending(x => x.time)
                    .First();
                
                _winTimeText.text = @$"To Beat: {slowestEntry.time.ToString(@"hh\:mm\:ss\.fff")}";
            }
            else 
                _winTimeText.text = @"To Beat: --\:--\:--\.---";
            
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

            foreach (var entry in _data.entries)
                entry.timeTicks = entry.time.Ticks;
            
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

        public void SaveCurrentEntry()
        {
            if (!IsCurrentTimePlaced())
                return;

            TimeSpan currentTime = _stopwatch.Elapsed;

            int slotIndex = -1;
            TimeSpan slowestTime = TimeSpan.MinValue;

            for (int i = 0; i < _data.entries.Length; i++)
            {
                if (!_data.entries[i].hasRecord)
                {
                    slotIndex = i;
                    break;
                }

                if (_data.entries[i].time > slowestTime)
                {
                    slowestTime = _data.entries[i].time;
                    slotIndex = i;
                }
            }

            _data.entries[slotIndex].hasRecord = true;
            _data.entries[slotIndex].name = string.IsNullOrWhiteSpace(_leaderBoardInput.text) ? "   " : _leaderBoardInput.text.Substring(0, 3).ToUpper();
            _data.entries[slotIndex].time = currentTime;

            Array.Sort(_data.entries, (x, y) =>
            {
                if (!x.hasRecord && !y.hasRecord) return 0;
                if (!x.hasRecord) return 1;
                if (!y.hasRecord) return -1;
                return x.time.CompareTo(y.time);
            });

            Save();
        }

        public void ShowWinNameEntry() => _winNameEntry.SetActive(true);
    }
}