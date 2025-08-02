using Microsoft.AspNetCore.Mvc;
using TaskManagementApi.Services;

namespace TaskManagementApi.Controllers
{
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
        public IActionResult GetTasks([FromQuery] string? keyword, [FromQuery] Models.TaskStatus? status)
        {
            var tasks = _taskService.GetAllTasks(keyword, status);
            return Ok(tasks);
        }

        [HttpGet("{id}")]
        public IActionResult GetTask(Guid id)
        {
            var task = _taskService.GetTaskById(id);
            if (task == null)
                return NotFound();
            return Ok(task);
        }

        [HttpPost]
        public IActionResult CreateTask([FromBody] Models.Task task)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var createdTask = _taskService.CreateTask(task);
            return CreatedAtAction(nameof(GetTask), new { id = createdTask.Id }, createdTask);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateTask(Guid id, [FromBody] Models.Task task)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var success = _taskService.UpdateTask(id, task);
            if (!success)
                return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteTask(Guid id)
        {
            var success = _taskService.DeleteTask(id);
            if (!success)
                return NotFound();
            return NoContent();
        }
    }
}
