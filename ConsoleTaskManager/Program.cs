using ConsoleTaskManager.Services;
using ConsoleTaskManager.Helpers;

namespace ConsoleTaskManager
{
    internal class Program
    {
        private static TaskService _taskService = new TaskService();

        static void Main(string[] args)
        {
            bool isRunning = true;

            while (isRunning)
            {
                ConsoleHelper.ShowMenu();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddTask();
                        break;

                    case "2":
                        RemoveTask();
                        break;

                    case "3":
                        ShowTasks();
                        break;

                    case "0":
                        isRunning = false;
                        break;

                    default:
                        ConsoleHelper.ShowError("Nieprawidłowa opcja!");
                        break;
                }

                if (isRunning)
                    ConsoleHelper.Pause();
            }
        }

        private static void AddTask()
        {
            Console.Write("Podaj nazwę zadania: ");
            string title = Console.ReadLine();

            try
            {
                _taskService.AddTask(title);
                ConsoleHelper.ShowSuccess("Zadanie dodane poprawnie.");
            }
            catch (ArgumentException ex)
            {
                ConsoleHelper.ShowError(ex.Message);
            }
        }

        private static void RemoveTask()
        {
            ShowTasks();
            Console.Write("Podaj ID zadania do usunięcia: ");

            if (int.TryParse(Console.ReadLine(), out int id))
            {
                bool removed = _taskService.RemoveTask(id);

                if (removed)
                    ConsoleHelper.ShowSuccess("Zadanie usunięte.");
                else
                    ConsoleHelper.ShowError("Nie znaleziono zadania.");
            }
            else
            {
                ConsoleHelper.ShowError("Nieprawidłowe ID.");
            }
        }

        private static void ShowTasks()
        {
            var tasks = _taskService.GetAllTasks();

            if (!tasks.Any())
            {
                ConsoleHelper.ShowInfo("Brak zadań.");
                return;
            }

            Console.WriteLine("\nLista zadań:");
            foreach (var task in tasks)
            {
                Console.WriteLine($"[{task.Id}] {task.Title}");
            }
        }
    }
}