namespace CountdownReminder.Core;

public class CustomCounter
{
    public string? TrackerName { get; set; }
    public DateTime StartedTimerTime { get; set; }
    public TimeSpan DurationOfTimer { get; set; }
    public bool ChoiceForStoppingAtEndOfDuration { get; set; }
    public bool ManualResetTimer { get; set; }
    public DateTime? ManualPauseTimer { get; set; }
    public DateTime? StoppedTimerTime { get; set; }

    public TimeSpan ElapsedTime(DateTime currentTime)
    {
        var endTime = StoppedTimerTime ?? currentTime;
        System.TimeSpan elapsedTime = endTime.Subtract(StartedTimerTime);
        return elapsedTime;
    }

    public TimeSpan RemainingTime(DateTime currentTime)
    {
        var remainingTime = DurationOfTimer - ElapsedTime(currentTime);
        if (remainingTime <= TimeSpan.Zero && ChoiceForStoppingAtEndOfDuration)
        {
            return TimeSpan.Zero;
        }
        else
        {
            return remainingTime;
        }
    }

    public bool Overtime(DateTime currentTime)
    {
        return RemainingTime(currentTime) < TimeSpan.Zero;
    }

    public void StopTimer(DateTime stopTime)
    {
        StoppedTimerTime = stopTime;
    }

    public void ResetTimer(DateTime currentTime)
    {
        StartedTimerTime = currentTime;
        StoppedTimerTime = null;
    }
}