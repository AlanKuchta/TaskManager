using ConsoleTaskManager.Models;

namespace ConsoleTaskManager.Services
{
    public class TaskService
    {
        private readonly List<TaskItem> _tasks = new();
        private int _nextId = 1;

        public void AddTask(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Tytuł zadania nie może być pusty.");

            var task = new TaskItem
            {
                Id = _nextId++,
                Title = title,
                IsCompleted = false
            };

            _tasks.Add(task);
        }

        public bool RemoveTask(int id)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);

            if (task == null)
                return false;

            _tasks.Remove(task);
            return true;
        }

        public List<TaskItem> GetAllTasks()
        {
            return _tasks;
        }
    }
}