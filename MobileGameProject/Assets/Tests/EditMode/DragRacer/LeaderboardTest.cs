using System;
using System.Linq;
using NUnit.Framework;
using MobileGameProject.DragRacer;

public class LeaderboardTests
{
    private LeaderboardData CreateEmpty()
    {
        return new LeaderboardData();
    }

    private LeaderboardData CreateLeaderboard(int count)
    {
        LeaderboardData data = new LeaderboardData();
        for (int i = 0; i < count; i++)
        {
            data.entries[i].hasRecord = true;
            data.entries[i].name = $"P{i}";
            data.entries[i].time = TimeSpan.FromSeconds(10 + i);
        }
        
        return data;
    }

    private LeaderboardData CreateFullLeaderboard() => CreateLeaderboard(10);
}