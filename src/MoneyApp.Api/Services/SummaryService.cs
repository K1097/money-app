using MoneyApp.Api.Dtos;
using MoneyApp.Api.Models;

namespace MoneyApp.Api.Services;

public class SummaryService
{
    public MonthlySummaryResponse Monthly(IEnumerable<Expense> expenses, int year, int month)
    {
        var target = expenses.Where(e => e.SpentOn.Year == year && e.SpentOn.Month == month).ToList();
        var byCategory = target
            .GroupBy(e => e.CategoryId)
            .Select(g => new CategoryTotal(g.Key, g.Sum(x => x.Amount)))
            .OrderBy(c => c.CategoryId)
            .ToList();
        return new MonthlySummaryResponse(year, month, target.Sum(e => e.Amount), byCategory);
    }
}
