namespace BugReports.NUnit3TestAdapter.v6_1_0.WithDependencyModel;

using NUnit.Framework;

[TestFixture, FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
[Parallelizable(ParallelScope.All)]
internal sealed class CalculatorTest
{
    [Test]
    public void OnePlusTwoIsThree()
    {
        Assert.That(Sum(1, 2), Is.EqualTo(3));
    }

    private int Sum(int x, int y)
    {
        return x + y;
    }
}
