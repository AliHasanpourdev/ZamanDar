namespace ZamanDar.Domain.Entities;

public static class TaskGraph
{
    public static HashSet<int> ReachableFrom(int start, ILookup<int, int> links)
    {
        var visited = new HashSet<int>();
        var pending = new Stack<int>(links[start]);
        while (pending.TryPop(out var current))
        {
            if (!visited.Add(current)) continue;
            foreach (var next in links[current])
                pending.Push(next);
        }

        return visited;
    }
}
