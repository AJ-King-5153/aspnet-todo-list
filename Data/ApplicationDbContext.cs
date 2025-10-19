// ApplicationDbContext.cs
// This is the database context, it's the bridge between the C# code and the database

using Microsoft.EntityFrameworkCore;
using TodoList.Models;

namespace TodoList.Data
{
    public class ApplicationDbContext : DbContext
    {
        // Constructor that accepts options
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        
        // This creates a "TodoItems" table in the database
        // user interacts with this property to query/add/update/delete tasks
        public DbSet<TodoItem> TodoItems { get; set; }
    }
}