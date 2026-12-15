using CountdownReminder.Core;

namespace CountdownReminder.Tests;


public class CustomCounterTests
{
    [Fact]
    public void StopCountAfter3Days()
    {
        //Arrange  -- 96 hours has passed
        var customCounter = new CustomCounter();
        customCounter.StartedTimerTime = new DateTime(2026, 12, 20, 1, 0, 0);
        // public DateTime(int year, int month, int day, int hour, int minute, int second);
        var currentTime = new DateTime(2026, 12, 24, 1, 0, 0);
        customCounter.DurationOfTimer = TimeSpan.FromDays(3);
        customCounter.ChoiceForStoppingAtEndOfDuration = true;

        //Act
        var remainingTime = customCounter.RemainingTime(currentTime);

        //Assert
        Assert.Equal(TimeSpan.Zero, remainingTime);
    }
    [Fact]
    public void CountKeepsGoingAfterWithoutAutoStop()
    {
        // Arrange -- 96 hours passed and keeps going
        var customCounter = new CustomCounter();
        customCounter.StartedTimerTime = new DateTime(2026, 12, 20, 1, 0, 0);
        var currentTime = new DateTime(2026, 12, 24, 1, 0, 0);
        customCounter.DurationOfTimer = TimeSpan.FromDays(3);
        customCounter.ChoiceForStoppingAtEndOfDuration = false;

        // Act
        var remainingTime = customCounter.RemainingTime(currentTime);

        // Assert
        Assert.Equal(TimeSpan.FromHours(-24), remainingTime);
    }
    [Fact]
    public void BeforeCountIsFinishedWithAutomaticStop()
    {
        //Arrange  -- 48 hours has passed
        var customCounter = new CustomCounter();
        customCounter.StartedTimerTime = new DateTime(2026, 12, 20, 1, 0, 0);
        // public DateTime(int year, int month, int day, int hour, int minute, int second);
        var currentTime = new DateTime(2026, 12, 22, 1, 0, 0);
        customCounter.DurationOfTimer = TimeSpan.FromDays(3);
        customCounter.ChoiceForStoppingAtEndOfDuration = true;

        //Act
        var remainingTime = customCounter.RemainingTime(currentTime);

        //Assert
        Assert.Equal(TimeSpan.FromHours(24), remainingTime);
    }
    [Fact]
    public void BeforeCountIsFinishedWithoutAutomaticStop()
    {
        //Arrange  -- 48 hours has passed
        var customCounter = new CustomCounter();
        customCounter.StartedTimerTime = new DateTime(2026, 12, 20, 1, 0, 0);
        // public DateTime(int year, int month, int day, int hour, int minute, int second);
        var currentTime = new DateTime(2026, 12, 22, 1, 0, 0);
        customCounter.DurationOfTimer = TimeSpan.FromDays(3);
        customCounter.ChoiceForStoppingAtEndOfDuration = false;

        //Act
        var remainingTime = customCounter.RemainingTime(currentTime);

        //Assert
        Assert.Equal(TimeSpan.FromHours(24), remainingTime);
    }
    [Fact]
    public void StopsExactlyAtCountdown()
    {
        //Arrange  -- 72 hours has passed
        var customCounter = new CustomCounter();
        customCounter.StartedTimerTime = new DateTime(2026, 12, 20, 1, 0, 0);
        // public DateTime(int year, int month, int day, int hour, int minute, int second);
        var currentTime = new DateTime(2026, 12, 23, 1, 0, 0);
        customCounter.DurationOfTimer = TimeSpan.FromDays(3);
        customCounter.ChoiceForStoppingAtEndOfDuration = true;

        //Act
        var remainingTime = customCounter.RemainingTime(currentTime);

        //Assert
        Assert.Equal(TimeSpan.Zero, remainingTime);
    }
}
