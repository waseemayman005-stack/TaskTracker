
using System.Text.Json.Serialization;

namespace TaskTracker.Models
{
    public class TaskItem
    {
        [JsonConstructor]
        public TaskItem(int id, string title)
        {
            Id = id;
            Title = title;
        }

        public int Id { get; }
        public string Title { get; }
        public bool IsComplete { get; private set; }

        public void MarkComplete()
        {
            IsComplete = true;
        }
    }
}
