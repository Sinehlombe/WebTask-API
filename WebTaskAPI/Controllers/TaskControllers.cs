using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebTask_API.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebTask_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TasksController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Tasks
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TaskItem>>> GetTasks()
        {
            return await _context.Tasks.Include(t => t.Assignee).ToListAsync();
        }

        // GET: api/Tasks/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TaskItem>> GetTask(int id)
        {
            var task = await _context.Tasks.Include(t => t.Assignee).FirstOrDefaultAsync(t => t.Id == id);

            if (task == null)
            {
                return NotFound();
            }

            return task;
        }

        // POST: api/Tasks
        [HttpPost]
        public async Task<ActionResult<TaskItem>> PostTask(TaskItem task)
        {
            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTask), new { id = task.Id }, task);
        }

        // PUT: api/Tasks/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTask(int id, TaskItem task)
        {
            if (id != task.Id)
            {
                return BadRequest();
            }

            _context.Entry(task).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TaskExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/Tasks/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null)
            {
                return NotFound();
            }

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // GET: api/Tasks/expired
        [HttpGet("expired")]
        public async Task<ActionResult<IEnumerable<TaskItem>>> GetExpiredTasks()
        {
            return await _context.Tasks
                .Include(t => t.Assignee)
                .Where(t => t.DueDate < DateTime.Now)
                .ToListAsync();
        }

        // GET: api/Tasks/active
        [HttpGet("active")]
        public async Task<ActionResult<IEnumerable<TaskItem>>> GetActiveTasks()
        {
            return await _context.Tasks
                .Include(t => t.Assignee)
                .Where(t => t.DueDate >= DateTime.Now)
                .ToListAsync();
        }

        // GET: api/Tasks/date/{date}
        [HttpGet("date/{date}")]
        public async Task<ActionResult<IEnumerable<TaskItem>>> GetTasksByDate(DateTime date)
        {
            return await _context.Tasks
                .Include(t => t.Assignee)
                .Where(t => t.DueDate.Date == date.Date)
                .ToListAsync();
        }

        // GET: api/Tasks/user/{userId}
        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<TaskItem>>> GetTasksByUser(int userId)
        {
            return await _context.Tasks
                .Include(t => t.Assignee)
                .Where(t => t.AssigneeId == userId)
                .ToListAsync();
        }

        private bool TaskExists(int id)
        {
            return _context.Tasks.Any(e => e.Id == id);
        }
    }
}