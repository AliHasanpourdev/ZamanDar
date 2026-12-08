using NUnit.Framework;
using Shouldly;
using ZamanDar.Domain.Entities;

namespace ZamanDar.Domain.UnitTests.Entities;

public class TaskGraphTests
{
    [Test]
    public void ReachableFrom_SharedPathsAndCycle_VisitsEachReachableTask()
    {
        (int From, int To)[] edges = [(1, 2), (1, 3), (2, 4), (3, 4), (4, 2), (5, 6)];
        TaskGraph.ReachableFrom(1, edges.ToLookup(edge => edge.From, edge => edge.To))
            .Order().ShouldBe(new[] { 2, 3, 4 });
    }
}
