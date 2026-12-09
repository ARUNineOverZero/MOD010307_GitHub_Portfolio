using System;
using NUnit.Framework;
using MobileGameProject.DragRacer;

public class LeaderboardTests
{
    private LeaderboardData CreateFull()
    {
        var data = new LeaderboardData();
        for (int i = 0; i < 10; i++)
        {
            data.entries[i].hasRecord = true;
            data.entries[i].name = $"P{i}";
            data.entries[i].time = TimeSpan.FromSeconds(10 + i);
        }
        return data;
    }

    [TestCase(9,   true)]
    [TestCase(18.5, true)]
    [TestCase(19,  false)]
    [TestCase(20,  false)]
    [TestCase(5,   true)]
    public void IsTimePlacedFullLeaderboard(double seconds, bool expected)
    {
        var data = CreateFull();
        var time = TimeSpan.FromSeconds(seconds);

        bool result = LeaderboardManager.IsTimePlaced(data, time);

        Assert.AreEqual(expected, result, 
            $"Time {seconds}s should {(expected ? "" : "not ")}place");
    }

    [TestCase(0)]
    [TestCase(3)]
    [TestCase(9)]
    public void FindSlotIndexReturnsFirstEmpty(int filledCount)
    {
        var data = new LeaderboardData();
        for (int i = 0; i < filledCount; i++)
        {
            data.entries[i].hasRecord = true;
            data.entries[i].time = TimeSpan.FromSeconds(10 + i);
        }

        Assert.AreEqual(filledCount, LeaderboardManager.FindSlotIndex(data));
    }

    [TestCase(9,   0)]
    [TestCase(12,  2)]
    [TestCase(15,  5)]
    [TestCase(18.9, 9)] 
    [TestCase(19,  -1)]
    [TestCase(20,  -1)]
    public void GetTimeIndexReturnsCorrectRank(double seconds, int expectedIndex)
    {
        var data = CreateFull();
        var time = TimeSpan.FromSeconds(seconds);

        Assert.AreEqual(expectedIndex, LeaderboardManager.GetTimeIndex(data, time));
    }
}