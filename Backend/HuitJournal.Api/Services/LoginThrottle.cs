using System.Collections.Concurrent;

namespace HuitJournal.Api.Services;

/// <summary>
/// Temporarily locks an account name after repeated wrong passwords, so a password cannot be
/// guessed by trying many times. In-memory: the API runs as a single instance.
/// </summary>
public static class LoginThrottle
{
    public const int MaxFailures = 5;
    public static readonly TimeSpan FailureWindow = TimeSpan.FromMinutes(15);
    public static readonly TimeSpan LockDuration = TimeSpan.FromMinutes(5);

    private sealed record Entry(int Failures, DateTime FirstFailureUtc, DateTime? LockedUntilUtc);
    private static readonly ConcurrentDictionary<string, Entry> Entries = new();

    private static string Key(string? usernameOrEmail) => (usernameOrEmail ?? string.Empty).Trim().ToLowerInvariant();

    public static TimeSpan? LockedFor(string? usernameOrEmail)
    {
        if (!Entries.TryGetValue(Key(usernameOrEmail), out var e) || e.LockedUntilUtc == null) return null;
        var left = e.LockedUntilUtc.Value - DateTime.UtcNow;
        return left > TimeSpan.Zero ? left : null;
    }

    public static void Failed(string? usernameOrEmail)
    {
        var now = DateTime.UtcNow;
        Entries.AddOrUpdate(Key(usernameOrEmail),
            _ => new Entry(1, now, null),
            (_, e) =>
            {
                if (e.LockedUntilUtc != null && e.LockedUntilUtc <= now || now - e.FirstFailureUtc > FailureWindow) e = new Entry(0, now, null);
                var failures = e.Failures + 1;
                return new Entry(failures, e.FirstFailureUtc, failures >= MaxFailures ? now + LockDuration : e.LockedUntilUtc);
            });
    }

    public static void Succeeded(string? usernameOrEmail) => Entries.TryRemove(Key(usernameOrEmail), out _);
}
