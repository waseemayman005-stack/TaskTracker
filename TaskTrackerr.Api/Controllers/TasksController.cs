


using Microsoft.AspNetCore.Mvc;
using TaskTrackerr.Api.Services;
using System.Threading.Tasks;

namespace TaskTrackerr.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private TaskApiService service;

        public TasksController(TaskApiService service)
        {
            this.service = service;
        }

        // Show all tasks
        [HttpGet]
        public async Task<IActionResult> GetAllTasks()
        {
            var tasks = await service.GetAllTasksAsync();
            return Ok(tasks);
        }

        // Show one task
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTaskById(int id)
        {
            var task = await service.GetTaskByIdAsync(id);

            if (task == null)
                return NotFound();

            return Ok(task);
        }

        // Add a new task
        [HttpPost]
        public async Task<IActionResult> AddTask(TaskRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Title))
                return BadRequest("Task title cannot be empty.");

            var task = await service.AddTaskAsync(request.Title);

            return Ok(task);
        }

        // Update a task
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(int id, TaskRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Title))
                return BadRequest("Task title cannot be empty.");

            var task = await service.UpdateTaskAsync(id, request.Title);

            if (task == null)
                return NotFound();

            return Ok(task);
        }

        // Delete a task
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            bool result = await service.DeleteTaskAsync(id);

            if (result == false)
                return NotFound();

            return NoContent();
        }
    }

    public class TaskRequest
    {
        public string Title { get; set; } = "";
    }
}
