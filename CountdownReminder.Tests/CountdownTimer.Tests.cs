using CountdownReminder.Core;

namespace CountdownReminder.Tests;


public class CountdownTimerTests
{
    [Fact]
    public void StopCountAfter3Days()
    {
        //Arrange  -- 96 hours has passed
        var customCounter = new CountdownTimer();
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
        var customCounter = new CountdownTimer();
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
        var customCounter = new CountdownTimer();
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
        var customCounter = new CountdownTimer();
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
        var customCounter = new CountdownTimer();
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
    [Theory]
    [InlineData(48, false, false)]
    [InlineData(48, true, false)]
    [InlineData(72, false, false)]
    [InlineData(72, true, false)]
    [InlineData(96, false, true)]
    [InlineData(96, true, false)]


    public void OvertimeWorksAsIntended(int elapsedHours, bool autoStop, bool expectedOvertime)
    {
        //Arrange  
        var customCounter = new CountdownTimer();
        customCounter.StartedTimerTime = new DateTime(2026, 12, 20, 1, 0, 0);
        // public DateTime(int year, int month, int day, int hour, int minute, int second);

        var currentTime = customCounter.StartedTimerTime.AddHours(elapsedHours);

        customCounter.ChoiceForStoppingAtEndOfDuration = autoStop;
        customCounter.DurationOfTimer = TimeSpan.FromDays(3);

        //Act
        var actualOvertime = customCounter.Overtime(currentTime);

        //Assert

        Assert.Equal(expectedOvertime, actualOvertime);
    }

    [Fact]
    public void ManualStopTDD()
    {
        //Arrange  -- 24 hours has passed

        var customCounter = new CountdownTimer();
        customCounter.StartedTimerTime = new DateTime(2026, 12, 20, 12, 0, 0);
        var stopTime = customCounter.StartedTimerTime.AddHours(24);
        var currentTime = stopTime.AddHours(24);
        customCounter.DurationOfTimer = TimeSpan.FromDays(3);

        // public DateTime(int year, int month, int day, int hour, int minute, int second);

        //Act

        customCounter.StopTimer(stopTime);
        var remainingTime = customCounter.RemainingTime(currentTime);

        //Assert
        Assert.Equal(TimeSpan.FromHours(48), remainingTime);
        Assert.Equal(stopTime, customCounter.StoppedTimerTime);
    }
    [Fact]
    public void ManualResetTimerTDD()
    {
        //Arrange  -- 24 hours has passed

        var customCounter = new CountdownTimer();
        customCounter.StartedTimerTime = new DateTime(2026, 12, 20, 12, 0, 0);
        var stopTime = customCounter.StartedTimerTime.AddHours(24);
        var currentTime = stopTime.AddHours(12);
        customCounter.DurationOfTimer = TimeSpan.FromHours(72);

        // public DateTime(int year, int month, int day, int hour, int minute, int second);

        //Act

        customCounter.StopTimer(stopTime);
        customCounter.ResetTimer(currentTime);
        var remainingTime = customCounter.RemainingTime(currentTime);

        //Assert

        Assert.Equal(currentTime, customCounter.StartedTimerTime);
        Assert.Null(customCounter.StoppedTimerTime);
        Assert.Equal(TimeSpan.FromHours(72), customCounter.DurationOfTimer);
        Assert.Equal(TimeSpan.FromHours(72), remainingTime);
    }
}