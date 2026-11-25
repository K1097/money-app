using MoneyApp.Api.Models;
using MoneyApp.Api.Services;

namespace MoneyApp.Api.Tests;

public class SummaryServiceTests
{
    private readonly SummaryService _svc = new();

    private static Expense E(int cat, decimal amount, int y, int m, int d) =>
        new() { CategoryId = cat, Amount = amount, SpentOn = new DateOnly(y, m, d) };

    [Fact]
    public void Monthly_SumsTotalAndPerCategory_IgnoringOtherMonths()
    {
        var expenses = new[]
        {
            E(1, 1_000m, 2030, 5, 1),
            E(1, 500m, 2030, 5, 31),
            E(2, 300m, 2030, 5, 15),
            E(2, 9_999m, 2030, 6, 1),
            E(1, 9_999m, 2029, 5, 10),
        };

        var s = _svc.Monthly(expenses, 2030, 5);

        Assert.Equal(1_800m, s.Total);
        Assert.Equal(2, s.ByCategory.Count);
        Assert.Equal(1_500m, s.ByCategory.Single(c => c.CategoryId == 1).Total);
        Assert.Equal(300m, s.ByCategory.Single(c => c.CategoryId == 2).Total);
    }

    [Fact]
    public void Monthly_EmptyList_TotalIsZero()
    {
        var s = _svc.Monthly(Array.Empty<Expense>(), 2030, 5);

        Assert.Equal(0m, s.Total);
        Assert.Empty(s.ByCategory);
    }
}
