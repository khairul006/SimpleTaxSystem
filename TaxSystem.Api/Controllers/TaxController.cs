// TaxSystem.Api/Controllers/TaxController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TaxSystem.Api.Security;
using TaxSystem.Core.Dtos;
using TaxSystem.Core.Interfaces;

namespace TaxSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")] // Routes to: api/tax
public class TaxController : ControllerBase
{
    private readonly ITaxService _taxService;
    private readonly ILogger<TaxController> _logger;

    // Injecting our core interface via DI
    public TaxController(ITaxService taxService, ILogger<TaxController> logger)
    {
        _taxService = taxService;
        _logger = logger;
    }

    [Authorize]
    [HttpGet("me")]
    public IActionResult Me()
    {
        var allClaims = User.Claims.Select(c => new { c.Type, c.Value }).ToList();
        return Ok(new { allClaims });
    }

    [HttpGet]
    [Authorize(Roles = Roles.Admin)]
    public IActionResult Get()
    {
        return Ok("Protected data");
    }

    [HttpPost("calculate")]
    public ActionResult<TaxResultResponse> Calculate([FromBody] CalculateTaxRequest request)
    {
        _logger.LogInformation("Received tax calculation request for region: {Region}", request.Region);

        // Note: .NET automatically validates [Required] and [Range] validation attributes.
        // If the client sends an invalid payload, an automatic 400 Bad Request is returned 
        // before code even executes inside this block.

        var response = _taxService.CalculateTax(request);

        return Ok(response); // HTTP 200
    }
}