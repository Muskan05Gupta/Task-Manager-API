using Microsoft.AspNetCore.Mvc;
using TaskManager.Api.Models;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private static readonly List<TaskItem> _tasks = new List<TaskItem>();

    [HttpGet]
    public IActionResult GetTasks()
    {
        return Ok(_tasks);
    }

    [HttpPost]
    public IActionResult AddTask([FromBody] TaskItem task)
    {
        task.Id = Guid.NewGuid();
        task.IsCompleted = false;
        _tasks.Add(task);
        return CreatedAtAction(nameof(GetTasks), new { id = task.Id }, task);
    }

    [HttpPut("{id}")]
    public IActionResult UpdateTask(Guid id, [FromBody] TaskItem updatedTask)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        if (task == null) return NotFound();

        task.IsCompleted = updatedTask.IsCompleted;
        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteTask(Guid id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        if (task == null) return NotFound();
        
        _tasks.Remove(task);
        return NoContent();
    }
}