using CountdownReminder.Core;

namespace CountdownReminder.Tests;


public class CustomCounterTests
{

    /*     [Fact]
        public void SendReminderAfter3DaysHasPassed()
        {
            var counter = new ();
            var countTo72 = counter.Counter(72);
            var countTo71 = counter.Counter(71);

            Assert.Equal(countTo72, "Kast matsøppelet!");
            Assert.Equal(countTo71, "Kan vente med å kaste matsøppelet!");
        }
        [Fact]
        public void CountdownFrom0daysAndUp()
        {

        } */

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
}
