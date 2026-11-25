using System.ComponentModel.DataAnnotations;

namespace MoneyApp.Api.Dtos;

public class RegisterRequest
{
    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(100, MinimumLength = 8)]
    public string Password { get; set; } = string.Empty;
}

public class LoginRequest
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}

public record TokenResponse(string Token, DateTime ExpiresAt);

public class CategoryRequest
{
    [Required, StringLength(100, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;
}

public record CategoryResponse(int Id, string Name);

public class ExpenseRequest
{
    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }

    [Range(typeof(decimal), "0.01", "999999999999")]
    public decimal Amount { get; set; }

    [Required]
    public DateOnly? SpentOn { get; set; }

    [StringLength(500)]
    public string? Note { get; set; }
}

public record ExpenseResponse(int Id, int CategoryId, decimal Amount, DateOnly SpentOn, string? Note);

public record CategoryTotal(int CategoryId, decimal Total);

public record MonthlySummaryResponse(int Year, int Month, decimal Total, IReadOnlyList<CategoryTotal> ByCategory);

public class RepaymentRequest
{
    [Range(typeof(decimal), "1", "999999999999")]
    public decimal Principal { get; set; }

    [Range(0, 100)]
    public decimal AnnualRatePercent { get; set; }

    [Range(typeof(decimal), "1", "999999999999")]
    public decimal MonthlyPayment { get; set; }

    [Range(1900, 3000)]
    public int StartYear { get; set; }

    [Range(1, 12)]
    public int StartMonth { get; set; }
}

public record RepaymentRow(int Year, int Month, decimal Payment, decimal Interest, decimal PrincipalPaid, decimal Balance);

public record RepaymentResult(
    int Months,
    int EndYear,
    int EndMonth,
    decimal TotalInterest,
    decimal TotalPaid,
    IReadOnlyList<RepaymentRow> Schedule);
