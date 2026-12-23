using System.Diagnostics;
using RlRemapper;

static class PrecisionWaitChecks
{
    // Loose limits: this checks the behavior, not the speed of the computer.
    public static void Run()
    {
        using var wait = new PrecisionWait();
        var clock = Stopwatch.StartNew();
        foreach (long margin in new[] { PrecisionWait.PreciseMargin, PrecisionWait.LowCpuMargin })
            foreach (int hz in new[] { 1000, 250, 50 })
            {
                long period = Stopwatch.Frequency / hz, start = clock.ElapsedTicks;
                int polls = hz / 5;
                for (int i = 1; i <= polls; i++)
                {
                    wait.Until(clock, start + i * period, margin, CancellationToken.None);
                    if (clock.ElapsedTicks < start + i * period) throw new Exception($"Woke before the deadline at {hz} Hz.");
                }
                double seconds = (clock.ElapsedTicks - start) / (double)Stopwatch.Frequency;
                if (seconds > .3) throw new Exception($"{polls} polls at {hz} Hz took {seconds:F3} s instead of 0.2 s.");
            }
        long before = clock.ElapsedTicks;
        wait.Until(clock, before - Stopwatch.Frequency, PrecisionWait.PreciseMargin, CancellationToken.None);
        wait.Until(clock, before + 10 * Stopwatch.Frequency, PrecisionWait.PreciseMargin, new CancellationToken(true));
        if (clock.ElapsedTicks - before > Stopwatch.Frequency) throw new Exception("A passed deadline or a cancelled wait must return quickly.");
        Console.WriteLine("Precision wait checks passed.");
    }
}
