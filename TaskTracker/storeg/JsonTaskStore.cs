using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using TaskTracker.Models;
using TaskTracker.Abstractions;

namespace TaskTracker.Storage
{
    public class JsonTaskStore : ITaskStore
    {
        private readonly string filePath = "tasks.json";
        private List<TaskItem> tasks = new List<TaskItem>();
        private bool isLoaded = false;

        private async Task LoadAsync()
        {
            if (isLoaded)
                return;

            if (File.Exists(filePath))
            {
                string json = await File.ReadAllTextAsync(filePath);

                tasks = JsonSerializer.Deserialize<List<TaskItem>>(json)
                    ?? new List<TaskItem>();
            }

            isLoaded = true;
        }

        public async Task<IReadOnlyList<TaskItem>> GetAllAsync()
        {
            await LoadAsync();
            return tasks;
        }

        public async Task AddAsync(TaskItem task)
        {
            await LoadAsync();
            tasks.Add(task);
            await SaveFileAsync();
        }

        public async Task SaveAsync()
        {
            await LoadAsync();
            await SaveFileAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await LoadAsync();

            TaskItem? task = tasks.FirstOrDefault(item => item.Id == id);

            if (task != null)
            {
                tasks.Remove(task);
                await SaveFileAsync();
            }
        }

        private async Task SaveFileAsync()
        {
            string json = JsonSerializer.Serialize(
                tasks,
                new JsonSerializerOptions { WriteIndented = true }
            );

            await File.WriteAllTextAsync(filePath, json);
        }
    }
}



