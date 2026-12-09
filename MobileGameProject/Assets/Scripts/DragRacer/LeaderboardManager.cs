using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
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
        private string FilePath => Path.Combine(_directoryPath, _fileName);

        public void Awake()
        {
            _directoryPath = Path.Combine(Application.persistentDataPath, "DR");
            Directory.CreateDirectory(_directoryPath);
            Load();
            _stopwatch = new Stopwatch();
        }

        private void Load()
        {
            _data = File.Exists(FilePath)
                ? JsonUtility.FromJson<LeaderboardData>(File.ReadAllText(FilePath))
                : new LeaderboardData();

            SyncTicksToTime();
        }

        public void StartWatch()
        {
            _stopwatch.Restart();

            var slowest = GetSlowestRecord();
            _winTimeText.text = slowest != null
                ? $"To Beat: {FormatTime(slowest.time)}"
                : "To Beat: --:--:--.---";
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

        public void UpdateText() => _text.text = FormatTime(_stopwatch.Elapsed);

        public void Save()
        {
            SyncTimeToTicks();
            File.WriteAllText(FilePath, JsonUtility.ToJson(_data, true));
        }

        public bool IsCurrentTimePlaced() => IsTimePlaced(_data, _stopwatch.Elapsed);

        
        public static bool IsTimePlaced(LeaderboardData data, TimeSpan time)
        {
            if (data?.entries == null) return true;

            int recordCount = data.entries.Count(x => x.hasRecord);
            if (recordCount < 10)
                return true;

            return data.entries.Any(x => x.hasRecord && x.time > time);
        }

        public void SaveCurrentEntry()
        {
            if (!IsCurrentTimePlaced())
                return;

            int slotIndex = FindSlotIndex(_data);
            var entry = _data.entries[slotIndex];

            entry.hasRecord = true;
            entry.name = string.IsNullOrWhiteSpace(_leaderBoardInput.text)
                ? "   "
                : _leaderBoardInput.text.Substring(0, Math.Min(3, _leaderBoardInput.text.Length)).ToUpper().PadRight(3);
            entry.time = _stopwatch.Elapsed;

            SortEntries(_data);
            Save();
        }

        public void ShowWinNameEntry() => _winNameEntry.SetActive(true);

        public int GetCurrentTimeIndex() => GetTimeIndex(_data, _stopwatch.Elapsed);

        public static int GetTimeIndex(LeaderboardData data, TimeSpan time)
        {
            if (!IsTimePlaced(data, time))
                return -1;

            int betterCount = 0;
            for (int i = 0; i < data.entries.Length; i++)
            {
                if (!data.entries[i].hasRecord)
                    break;

                if (data.entries[i].time < time)
                    betterCount++;
                else
                    break;
            }

            return betterCount;
        }

        public void UpdateLeaderboardDisplay()
        {
            if (_leaderBoardInput != null)
                _leaderBoardInput.text = "";

            var displayEntries = new System.Collections.Generic.List<(string name, TimeSpan time, bool isPlayer)>();

            foreach (var entry in _data.entries)
            {
                if (entry.hasRecord)
                    displayEntries.Add((entry.name, entry.time, false));
            }

            TimeSpan currentTime = _stopwatch.Elapsed;
            if (IsTimePlaced(_data, currentTime))
            {
                int insertAt = 0;
                while (insertAt < displayEntries.Count && displayEntries[insertAt].time < currentTime)
                    insertAt++;

                displayEntries.Insert(insertAt, ("   ", currentTime, true));
            }

            while (displayEntries.Count < 10)
                displayEntries.Add(("---", TimeSpan.Zero, false));

            var sbLeft = new StringBuilder();
            var sbRight = new StringBuilder();

            for (int i = 0; i < 10; i++)
            {
                var e = displayEntries[i];
                string line = FormatLeaderboardLine(i, e.name, e.time, e.isPlayer);

                if (i < 5)
                    sbLeft.AppendLine(line);
                else
                    sbRight.AppendLine(line);
            }

            if (_leaderBoardLeft != null)
                _leaderBoardLeft.text = sbLeft.ToString();

            if (_leaderBoardRight != null)
                _leaderBoardRight.text = sbRight.ToString();
        }

        private string FormatLeaderboardLine(int index, string name, TimeSpan time, bool isPlayer)
        {
            string rank = (index + 1).ToString();
            string displayName = string.IsNullOrEmpty(name) ? "---" : name.PadRight(3);
            string content = $"{rank}.{(rank.Length == 1 ? "  " : " ")}{displayName} - {FormatTime(time)}";

            return isPlayer ? $"<color=#FF0000>{content}</color>" : content;
        }

        private void SyncTicksToTime()
        {
            foreach (var entry in _data.entries)
                entry.time = new TimeSpan(entry.timeTicks);
        }

        private void SyncTimeToTicks()
        {
            foreach (var entry in _data.entries)
                entry.timeTicks = entry.time.Ticks;
        }

        private LeaderboardEntry GetSlowestRecord()
        {
            return _data.entries
                .Where(x => x.hasRecord)
                .OrderByDescending(x => x.time)
                .FirstOrDefault();
        }

        public static int FindSlotIndex(LeaderboardData data)
        {
            for (int i = 0; i < data.entries.Length; i++)
                if (!data.entries[i].hasRecord)
                    return i;

            int worstIndex = 0;
            for (int i = 1; i < data.entries.Length; i++)
                if (data.entries[i].time > data.entries[worstIndex].time)
                    worstIndex = i;

            return worstIndex;
        }

        public static void SortEntries(LeaderboardData data)
        {
            Array.Sort(data.entries, (x, y) =>
            {
                if (!x.hasRecord && !y.hasRecord) return 0;
                if (!x.hasRecord) return 1;
                if (!y.hasRecord) return -1;
                return x.time.CompareTo(y.time);
            });
        }

        private string FormatTime(TimeSpan time) => time.ToString(@"hh\:mm\:ss\.fff");
    }
}