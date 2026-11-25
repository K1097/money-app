using MoneyApp.Api.Dtos;

namespace MoneyApp.Api.Services;

public class RepaymentException : Exception
{
    public RepaymentException(string message) : base(message) { }
}

public class RepaymentCalculator
{
    private const int MaxMonths = 1200;

    public RepaymentResult Calculate(decimal principal, decimal annualRatePercent, decimal monthlyPayment, int startYear, int startMonth)
    {
        if (principal <= 0) throw new RepaymentException("principal must be positive.");
        if (monthlyPayment <= 0) throw new RepaymentException("monthlyPayment must be positive.");
        if (annualRatePercent < 0) throw new RepaymentException("annualRatePercent must not be negative.");
        if (startMonth is < 1 or > 12) throw new RepaymentException("startMonth must be 1-12.");

        var monthlyRate = annualRatePercent / 100m / 12m;
        var firstInterest = Math.Round(principal * monthlyRate, 0, MidpointRounding.AwayFromZero);
        if (monthlyPayment <= firstInterest)
            throw new RepaymentException("monthlyPayment must exceed the first month's interest.");

        var rows = new List<RepaymentRow>();
        var balance = principal;
        decimal totalInterest = 0, totalPaid = 0;
        var year = startYear;
        var month = startMonth;

        while (balance > 0)
        {
            if (rows.Count >= MaxMonths) throw new RepaymentException("repayment period exceeds the supported maximum.");
            var interest = Math.Round(balance * monthlyRate, 0, MidpointRounding.AwayFromZero);
            var payment = balance + interest < monthlyPayment ? balance + interest : monthlyPayment;
            var principalPaid = payment - interest;
            balance -= principalPaid;
            totalInterest += interest;
            totalPaid += payment;
            rows.Add(new RepaymentRow(year, month, payment, interest, principalPaid, balance));

            if (balance > 0)
            {
                month++;
                if (month > 12) { month = 1; year++; }
            }
        }

        return new RepaymentResult(rows.Count, year, month, totalInterest, totalPaid, rows);
    }
}
