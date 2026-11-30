namespace UptimeWidget;

internal static class HourlySoundSchedule
{
    private static readonly TimeSpan DetectionWindow = TimeSpan.FromSeconds(5);

    public static bool IsHourBoundary(DateTime previous, DateTime current)
    {
        TimeSpan elapsed = current - previous;
        return elapsed >= TimeSpan.Zero
            && elapsed <= DetectionWindow
            && (previous.Date != current.Date || previous.Hour != current.Hour);
    }
}
