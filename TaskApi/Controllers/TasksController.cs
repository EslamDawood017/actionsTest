using Microsoft.AspNetCore.Mvc;
using TaskApi.Services;

namespace TaskApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly TaskService _taskService;

    public TasksController(TaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_taskService.GetAll());
    }

    [HttpPost]
    public IActionResult Create([FromBody] CreateTaskRequest request)
    {
        try
        {
            var created = _taskService.Add(request.Title);
            return CreatedAtAction(nameof(GetAll), new { id = created.Id }, created);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPatch("{id:int}/complete")]
    public IActionResult Complete(int id)
    {
        return _taskService.Complete(id) ? NoContent() : NotFound();
    }
}

public record CreateTaskRequest(string Title);
