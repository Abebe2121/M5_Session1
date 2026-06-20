

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TmsApi.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class AssessmentsController : ControllerBase
{
    private readonly ILogger<AssessmentsController> _logger;

    // ASP.NET Core injects ILogger automatically
    public AssessmentsController(ILogger<AssessmentsController> logger)
    {
        _logger = logger;
    }

    // GET /api/assessments/results
    // Returns a placeholder assessment result
    // Protected by [Authorize] on the class — no anonymous access
    [HttpGet("results")]
    public IActionResult GetResults()
    {
        var username = User.Identity?.Name ?? "unknown";
        _logger.LogInformation(
            "Assessment results accessed by {Username}", username);

        // Return placeholder data — real data comes in later modules
        var result = new AssessmentResult("CS-101", "S-001", "A");
        return Ok(result);
    }

    // GET /api/assessments
    // Returns a list of placeholder assessments
    // Also protected by [Authorize]
    [HttpGet]
    public IActionResult GetAll()
    {
        var username = User.Identity?.Name ?? "unknown";
        _logger.LogInformation(
            "All assessments accessed by {Username}", username);

        // Placeholder list — real data comes in later modules
        var results = new List<AssessmentResult>
        {
            new AssessmentResult("CS-101", "S-001", "A"),
            new AssessmentResult("CS-102", "S-002", "B"),
            new AssessmentResult("CS-103", "S-003", "A+")
        };

        return Ok(results);
    }
}
