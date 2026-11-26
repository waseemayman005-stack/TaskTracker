

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TaskTracker.Models;
using TaskTracker.Abstractions;

namespace TaskTracker.Storage
{
    public class InMemoryTaskStore : ITaskStore
    {
        private List<TaskItem> tasks = new List<TaskItem>();

        public Task<IReadOnlyList<TaskItem>> GetAllAsync()
        {
            IReadOnlyList<TaskItem> result = tasks;
            return Task.FromResult(result);
        }

        public Task AddAsync(TaskItem task)
        {
            tasks.Add(task);
            return Task.CompletedTask;
        }

        public Task SaveAsync()
        {
            return Task.CompletedTask;
        }

        public Task DeleteAsync(int id)
        {
            TaskItem? task = tasks.FirstOrDefault(item => item.Id == id);

            if (task != null)
            {
                tasks.Remove(task);
            }

            return Task.CompletedTask;
        }
    }
}
