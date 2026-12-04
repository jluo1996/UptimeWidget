using Xunit;

namespace UptimeWidget.Tests;

public sealed class HourlySoundScheduleTests
{
    [Fact]
    public void DetectsWholeHourBoundaryWithinDetectionWindow()
    {
        DateTime previous = new(2026, 11, 30, 10, 59, 59);
        DateTime current = new(2026, 11, 30, 11, 0, 1);

        Assert.True(HourlySoundSchedule.IsHourBoundary(previous, current));
    }

    [Fact]
    public void DoesNotReplayAfterDelayedOrUnchangedCheck()
    {
        DateTime previous = new(2026, 11, 30, 10, 59, 50);

        Assert.False(HourlySoundSchedule.IsHourBoundary(
            previous,
            new DateTime(2026, 11, 30, 11, 0, 0)));
        Assert.False(HourlySoundSchedule.IsHourBoundary(
            new DateTime(2026, 11, 30, 11, 0, 1),
            new DateTime(2026, 11, 30, 11, 0, 2)));
    }
}
