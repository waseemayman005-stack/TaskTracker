



using System;
using System.Linq;
using System.Threading.Tasks;
using TaskTracker.Models;
using TaskTracker.Abstractions;

namespace TaskTracker.Services
{
    public class TaskService
    {
        private ITaskStore store;

        public TaskService(ITaskStore store)
        {
            this.store = store;
        }

        public async Task AddTaskAsync(string title)
        {
            var tasks = await store.GetAllAsync();

            int nextId = tasks.Count == 0 ? 1 : tasks.Max(task => task.Id) + 1;

            TaskItem task = new TaskItem(nextId, title);

            await store.AddAsync(task);

            Console.WriteLine("Task added!");
        }

        public async Task ShowTasksAsync()
        {
            var tasks = await store.GetAllAsync();

            var openTasks = tasks
                .Where(task => !task.IsComplete)
                .OrderBy(task => task.Title)
                .ToList();

            if (openTasks.Count == 0)
            {
                Console.WriteLine("No tasks found.");
                return;
            }

            foreach (TaskItem task in openTasks)
                Console.WriteLine(task.Id + ". " + task.Title);
        }

        public async Task FinishTaskAsync(string title)
        {
            var tasks = await store.GetAllAsync();

            TaskItem? task = tasks.FirstOrDefault(item =>
                item.Title == title && !item.IsComplete);

            if (task is null)
            {
                Console.WriteLine("Task not found in task list!");
                return;
            }

            task.MarkComplete();
            await store.SaveAsync();

            Console.WriteLine("Task finished!");
        }

        public async Task ShowFinishedTasksAsync()
        {
            var tasks = await store.GetAllAsync();

            var finishedTasks = tasks
                .Where(task => task.IsComplete)
                .ToList();

            if (finishedTasks.Count == 0)
            {
                Console.WriteLine("No finished tasks.");
                return;
            }

            foreach (TaskItem task in finishedTasks)
                Console.WriteLine(task.Title);
        }
    }
}
