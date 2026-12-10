
using Microsoft.EntityFrameworkCore;
using TaskTracker.Models;

namespace TaskTrackerr.Api.Data
{
    public class TaskDbContext : DbContext
    {
        public TaskDbContext(DbContextOptions<TaskDbContext> options)
            : base(options)
        {
        }

        public DbSet<TaskItem> Tasks { get; set; }
    }
}
