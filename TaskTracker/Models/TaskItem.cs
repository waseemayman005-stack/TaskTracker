namespace TaskTracker.Models
{
    public class TaskItem
    {
        public TaskItem()
        {
        }

        public TaskItem(int id, string title)
        {
            Id = id;
            Title = title;
            CreatedAtUtc = DateTime.UtcNow;
        }

        public int Id { get; set; }
        public string Title { get; set; } = "";
        public bool IsComplete { get; set; }
        public DateTime CreatedAtUtc { get; set; }

        public void MarkComplete()
        {
            IsComplete = true;
        }
    }
}

