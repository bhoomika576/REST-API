using Microsoft.AspNetCore.Mvc;
using TodoApi.Models;
using TodoApi.Services;

namespace TodoApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoController : ControllerBase
    {
        private readonly TodoService _todoService;

        public TodoController()
        {
            _todoService = new TodoService(); // Instantiate the service
        }

        // GET: api/todoitems
        [HttpGet]
        public ActionResult<IEnumerable<TodoItem>> GetTodoItems()
        {
            return Ok(_todoService.GetAll());
        }

        // GET: api/todoitems/{id}
        [HttpGet("{id}")]
        public ActionResult<TodoItem> GetTodoItem(int id)
        {
            var todoItem = _todoService.GetById(id);
            if (todoItem == null)
            {
                return NotFound();
            }

            return Ok(todoItem);
        }

        // POST: api/todoitems
        [HttpPost]
        public ActionResult<IEnumerable<TodoItem>> PostTodoItem(TodoItem todoItem)
        {
            _todoService.Add(todoItem);
            // Return the updated list of todos
            return Ok(_todoService.GetAll());
        }

        // PUT: api/todoitems/{id}
        [HttpPut("{id}")]
        public ActionResult<IEnumerable<TodoItem>> PutTodoItem(int id, TodoItem todoItem)
        {
            if (!_todoService.Update(id, todoItem))
            {
                return NotFound();
            }

            // Return the updated list of todos
            return Ok(_todoService.GetAll());
        }

        // DELETE: api/todoitems/{id}
        [HttpDelete("{id}")]
        public ActionResult<IEnumerable<TodoItem>> DeleteTodoItem(int id)
        {
            if (!_todoService.Delete(id))
            {
                return NotFound();
            }

            // Return the updated list of todos
            return Ok(_todoService.GetAll());
        }
    }
}
