




using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskTrackerr.Api.Data;
using TaskTrackerr.Api.DTOs;
using TaskTracker.Models;

namespace TaskTrackerr.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly TaskDbContext db;

        public TasksController(TaskDbContext db)
        {
            this.db = db;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTasks()
        {
            var tasks = await db.Tasks
                .AsNoTracking()
                .OrderBy(task => task.Title)
                .ToListAsync();

            var result = tasks.Select(task => new TaskResponse
            {
                Id = task.Id,
                Title = task.Title,
                IsComplete = task.IsComplete,
                CreatedAtUtc = task.CreatedAtUtc
            }).ToList();

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTaskById(int id)
        {
            var task = await db.Tasks.FindAsync(id);

            if (task == null)
                return NotFound();

            var result = new TaskResponse
            {
                Id = task.Id,
                Title = task.Title,
                IsComplete = task.IsComplete,
                CreatedAtUtc = task.CreatedAtUtc
            };

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> AddTask(TaskRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Title))
                return BadRequest("Task title cannot be empty.");

            var task = new TaskItem
            {
                Title = request.Title.Trim(),
                IsComplete = false,
                CreatedAtUtc = DateTime.UtcNow
            };

            db.Tasks.Add(task);
            await db.SaveChangesAsync();

            var result = new TaskResponse
            {
                Id = task.Id,
                Title = task.Title,
                IsComplete = task.IsComplete,
                CreatedAtUtc = task.CreatedAtUtc
            };

            return CreatedAtAction(nameof(GetTaskById), new { id = task.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(int id, TaskRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Title))
                return BadRequest("Task title cannot be empty.");

            var task = await db.Tasks.FindAsync(id);

            if (task == null)
                return NotFound();

            task.Title = request.Title.Trim();

            await db.SaveChangesAsync();

            var result = new TaskResponse
            {
                Id = task.Id,
                Title = task.Title,
                IsComplete = task.IsComplete,
                CreatedAtUtc = task.CreatedAtUtc
            };

            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var task = await db.Tasks.FindAsync(id);

            if (task == null)
                return NotFound();

            db.Tasks.Remove(task);
            await db.SaveChangesAsync();

            return NoContent();
        }
    }
}
