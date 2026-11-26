

using System.Collections.Generic;
using System.Threading.Tasks;
using TaskTracker.Models;

namespace TaskTracker.Abstractions
{
    public interface ITaskStore
    {
        Task<IReadOnlyList<TaskItem>> GetAllAsync();
        Task AddAsync(TaskItem task);
        Task SaveAsync();
        Task DeleteAsync(int id);
    }
}
