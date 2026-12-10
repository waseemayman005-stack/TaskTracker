
namespace TaskTrackerr.Api.DTOs
{
    public class TaskResponse
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public bool IsComplete { get; set; }
        public DateTime CreatedAtUtc { get; set; }
    }
}

