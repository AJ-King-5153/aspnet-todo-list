//TodoItem.cs
// This is the data model - it represents what a to do item will look like
// Entity Framework will use this class to create a database table

namespace TodoList.Models
{
    public class TodoItem
    {
        // Primary key - EF Core recognizes "Id" automatically
        public int Id { get; set; }
        // The task description
        public string Title { get; set; } = string.Empty;
        // Whether the task is done or not
        public bool IsCompleted { get; set; }
        // When the task was created, good for sorting
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}