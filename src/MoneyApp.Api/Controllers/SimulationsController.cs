using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoneyApp.Api.Dtos;
using MoneyApp.Api.Services;

namespace MoneyApp.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/simulations")]
public class SimulationsController : ControllerBase
{
    private readonly RepaymentCalculator _calc;
    public SimulationsController(RepaymentCalculator calc) => _calc = calc;

    [HttpPost("repayment")]
    public ActionResult<RepaymentResult> Repayment(RepaymentRequest req)
    {
        try
        {
            return _calc.Calculate(req.Principal, req.AnnualRatePercent, req.MonthlyPayment, req.StartYear, req.StartMonth);
        }
        catch (RepaymentException ex)
        {
            ModelState.AddModelError(nameof(req.MonthlyPayment), ex.Message);
            return ValidationProblem(ModelState);
        }
    }
}
