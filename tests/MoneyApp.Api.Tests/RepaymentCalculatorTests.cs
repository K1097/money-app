using MoneyApp.Api.Services;

namespace MoneyApp.Api.Tests;

public class RepaymentCalculatorTests
{
    private readonly RepaymentCalculator _calc = new();

    [Fact]
    public void ZeroRate_DivisibleAmount_PaysEvenlyWithNoInterest()
    {
        // 300,000 / 100,000 = exactly 3 months, starting 2030-11 -> ends 2031-01
        var r = _calc.Calculate(300_000m, 0m, 100_000m, 2030, 11);

        Assert.Equal(3, r.Months);
        Assert.Equal(2031, r.EndYear);
        Assert.Equal(1, r.EndMonth);
        Assert.Equal(0m, r.TotalInterest);
        Assert.Equal(300_000m, r.TotalPaid);
        Assert.All(r.Schedule, row => Assert.Equal(0m, row.Interest));
        Assert.Equal(0m, r.Schedule[^1].Balance);
    }

    [Fact]
    public void WithInterest_MatchesHandCalculatedSchedule()
    {
        // 12% annual => 1% monthly.
        // m1: interest 1000, principal 49000, balance 51000
        // m2: interest  510, principal 49490, balance  1510
        // m3: interest   15 (15.1 rounded), pays 1525, balance 0
        var r = _calc.Calculate(100_000m, 12m, 50_000m, 2030, 11);

        Assert.Equal(3, r.Months);
        Assert.Equal(2031, r.EndYear);
        Assert.Equal(1, r.EndMonth);
        Assert.Equal(1_525m, r.TotalInterest);
        Assert.Equal(101_525m, r.TotalPaid);

        Assert.Equal(new[] { 1_000m, 510m, 15m }, r.Schedule.Select(x => x.Interest).ToArray());
        Assert.Equal(new[] { 50_000m, 50_000m, 1_525m }, r.Schedule.Select(x => x.Payment).ToArray());
        Assert.Equal(new[] { 49_000m, 49_490m, 1_510m }, r.Schedule.Select(x => x.PrincipalPaid).ToArray());
        Assert.Equal(new[] { 51_000m, 1_510m, 0m }, r.Schedule.Select(x => x.Balance).ToArray());
        Assert.Equal((2030, 11), (r.Schedule[0].Year, r.Schedule[0].Month));
        Assert.Equal((2030, 12), (r.Schedule[1].Year, r.Schedule[1].Month));
        Assert.Equal((2031, 1), (r.Schedule[2].Year, r.Schedule[2].Month));
    }

    [Fact]
    public void FinalPayment_IsSmallerThanMonthlyPayment()
    {
        // 250,000 at 0%, 100,000/month -> 100,000 + 100,000 + 50,000
        var r = _calc.Calculate(250_000m, 0m, 100_000m, 2030, 1);

        Assert.Equal(3, r.Months);
        Assert.Equal(50_000m, r.Schedule[^1].Payment);
        Assert.Equal(250_000m, r.TotalPaid);
        Assert.Equal((2030, 3), (r.EndYear, r.EndMonth));
    }

    [Fact]
    public void PaymentNotExceedingFirstInterest_Throws()
    {
        // 12% on 1,200,000 => first-month interest 12,000
        Assert.Throws<RepaymentException>(() => _calc.Calculate(1_200_000m, 12m, 12_000m, 2030, 1));
        Assert.Throws<RepaymentException>(() => _calc.Calculate(1_200_000m, 12m, 5_000m, 2030, 1));
    }

    [Fact]
    public void PaymentJustAboveFirstInterest_Succeeds()
    {
        var r = _calc.Calculate(1_200_000m, 12m, 12_001m, 2030, 1);
        Assert.True(r.Months > 1);
        Assert.Equal(0m, r.Schedule[^1].Balance);
    }
}
