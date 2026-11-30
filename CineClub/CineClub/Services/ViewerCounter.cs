using System.Collections.Concurrent;

namespace CineClub.Services;

// one counter per movie, shared by the whole app (Singleton)
public class ViewerCounter
{
    private readonly ConcurrentDictionary<string, int> _counts = new();   // thread-safe

    public int Increment(string movieId) =>
        _counts.AddOrUpdate(movieId, 1, (_, count) => count + 1);

    public int Decrement(string movieId) =>
        _counts.AddOrUpdate(movieId, 0, (_, count) => Math.Max(0, count - 1));
}