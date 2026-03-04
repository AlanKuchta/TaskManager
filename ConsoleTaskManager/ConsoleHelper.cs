namespace ConsoleTaskManager.Helpers
{
    public static class ConsoleHelper
    {
        public static void ShowMenu()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine("===== TASK MANAGER =====");
            Console.WriteLine("1 - Dodaj zadanie");
            Console.WriteLine("2 - Usuń zadanie");
            Console.WriteLine("3 - Wyświetl zadania");
            Console.WriteLine("0 - Wyjście");
            Console.WriteLine("========================");

            Console.ResetColor();
            Console.Write("Wybierz opcję: ");
        }

        public static void ShowError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\nBŁĄD: {message}");
            Console.ResetColor();
        }

        public static void ShowSuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n{message}");
            Console.ResetColor();
        }

        public static void ShowInfo(string message)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\n{message}");
            Console.ResetColor();
        }

        public static void Pause()
        {
            Console.WriteLine("\nNaciśnij dowolny klawisz, aby kontynuować...");
            Console.ReadKey();
        }
    }
}