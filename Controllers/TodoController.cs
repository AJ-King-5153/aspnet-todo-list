// Controllers/TodoController.cs
// Controllers handle HTTP requests and return responses
// Each method here is an "action" that responds to a specific URL

using Microsoft.AspNetCore.Mvc;
using TodoList.Data;
using TodoList.Models;
using Microsoft.EntityFrameworkCore;

namespace TodoList.Controllers
{
    public class TodoController : Controller
    {
        // Dependency Injection: ASP.NET Core automatically provides the database context
        private readonly ApplicationDbContext _context;

        public TodoController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Todo/Index
        // This displays the list of all tasks
        public async Task<IActionResult> Index()
        {
            // Get all tasks from database, ordered by creation date (newest first)
            var todos = await _context.TodoItems
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
            
            return View(todos); // give the list to the view
        }

        // GET: /Todo/Create
        // Shows the form to create a new task
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Todo/Create
        // Handles form submission to create a new task
        [HttpPost]
        [ValidateAntiForgeryToken] // Security: prevents CSRF attacks
        public async Task<IActionResult> Create(TodoItem todo)
        {
            if (ModelState.IsValid)
            {
                _context.TodoItems.Add(todo); // Add to database
                await _context.SaveChangesAsync(); // save context
                return RedirectToAction(nameof(Index)); // Go back to list
            }
            return View(todo); // If invalid, show form again with errors
        }

        // POST: /Todo/ToggleComplete/5
        // Toggles a task between completed and not completed
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleComplete(int id)
        {
            var todo = await _context.TodoItems.FindAsync(id);
            if (todo != null)
            {
                todo.IsCompleted = !todo.IsCompleted; // Flip the boolean
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: /Todo/Delete/5
        // Deletes a task
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var todo = await _context.TodoItems.FindAsync(id);
            if (todo != null)
            {
                _context.TodoItems.Remove(todo);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}