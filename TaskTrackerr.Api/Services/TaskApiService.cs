


using System.Collections.Generic;
using System.Threading.Tasks;
using TaskTracker.Models;
using TaskTracker.Abstractions;

namespace TaskTrackerr.Api.Services
{
    public class TaskApiService
    {
        private ITaskStore store;

        public TaskApiService(ITaskStore store)
        {
            this.store = store;
        }

        public async Task<IReadOnlyList<TaskItem>> GetAllTasksAsync()
        {
            var tasks = await store.GetAllAsync();
            return tasks;
        }

        public async Task<TaskItem?> GetTaskByIdAsync(int id)
        {
            var tasks = await store.GetAllAsync();

            foreach (var task in tasks)
            {
                if (task.Id == id)
                {
                    return task;
                }
            }

            return null;
        }

        public async Task<TaskItem> AddTaskAsync(string title)
        {
            var tasks = await store.GetAllAsync();
            int newId = 1;

            foreach (var task in tasks)
            {
                if (task.Id >= newId)
                {
                    newId = task.Id + 1;
                }
            }

            TaskItem newTask = new TaskItem(newId, title);
            await store.AddAsync(newTask);

            return newTask;
        }

        public async Task<TaskItem?> UpdateTaskAsync(int id, string title)
        {
            var oldTask = await GetTaskByIdAsync(id);

            if (oldTask == null)
            {
                return null;
            }

            TaskItem newTask = new TaskItem(id, title);

            if (oldTask.IsComplete)
            {
                newTask.MarkComplete();
            }

            await store.DeleteAsync(id);
            await store.AddAsync(newTask);

            return newTask;
        }

        public async Task<bool> DeleteTaskAsync(int id)
        {
            var task = await GetTaskByIdAsync(id);

            if (task == null)
            {
                return false;
            }

            await store.DeleteAsync(id);
            return true;
        }
    }
}
