using TodoApi.Models;

namespace TodoApi.Services
{
    public class TodoService
    {
        private readonly List<TodoItem> _todoItems;

        public TodoService()
        {
            // Hardcoded list of TodoItem objects
            _todoItems = new List<TodoItem>
            {
                new TodoItem { Id = 1, Name = "Go to a night club", IsComplete = false },
                new TodoItem { Id = 2, Name = "Attend a lecture", IsComplete = false },
                new TodoItem { Id = 3, Name = "Try not to sleep in class", IsComplete = false }
            };
        }

        public IEnumerable<TodoItem> GetAll() => _todoItems;

        public TodoItem? GetById(int id) =>
            _todoItems.FirstOrDefault(item => item.Id == id);

        public void Add(TodoItem todoItem)
        {
            todoItem.Id = _todoItems.Any()
                ? _todoItems.Max(item => item.Id) + 1
                : 1;

            _todoItems.Add(todoItem);
        }

        public bool Update(int id, TodoItem updatedItem)
        {
            var existingItem = GetById(id);
            if (existingItem is null) return false;

            existingItem.Name = updatedItem.Name;
            existingItem.IsComplete = updatedItem.IsComplete;
            return true;
        }

        public bool Delete(int id)
        {
            var item = GetById(id);
            if (item is null) return false;

            _todoItems.Remove(item);
            return true;
        }
    }
}
