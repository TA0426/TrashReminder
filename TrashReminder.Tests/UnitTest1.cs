namespace TrashReminder.Tests;

public class UnitTest1
{

    [Fact]
    public void SendReminderAfter3DaysHasPassed()
    {
        var counter = new counter();
        var countTo72 = counter.count(72);
        var countTo71 = counter.count(71);

        Assert.Equal(countTo72, "Kast matsøppelet!");
        Assert.Equal(countTo71, "Kan vente med å kaste matsøppelet!");
    }
    [Fact]
    public void CountdownFrom0daysAndUp()
    {

    }
}
