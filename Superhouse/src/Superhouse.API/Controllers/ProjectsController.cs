using Microsoft.AspNetCore.Mvc;
using Superhouse.Application.Services;

namespace Superhouse.API.Controllers;

[ApiController]
[Route("api/projects")]
public class ProjectsController : ControllerBase
{
    private readonly ProjectService _service;

    public ProjectsController(ProjectService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var projects = await _service.GetProjectsAsync();
        return Ok(projects);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProjectRequest request)
    {
        await _service.CreateProjectAsync(request.Name, request.Description);
        return Ok();
    }
}

public record CreateProjectRequest(string Name, string Description);
