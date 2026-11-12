



using System;
using System.Threading.Tasks;
using TaskTracker.Services;
using TaskTracker.Storage;

class Program
{
    static async Task Main()
    {
        TaskService service = new TaskService(new JsonTaskStore());

        bool running = true;

        while (running)
        {
            Console.WriteLine("\nMy Task List");
            Console.WriteLine("1. Add task");
            Console.WriteLine("2. Show tasks");
            Console.WriteLine("3. Finish task");
            Console.WriteLine("4. Show finished tasks");
            Console.WriteLine("5. Exit");

            Console.Write("Choose: ");
            string choice = ValidInput();

            if (choice == "1")
            {
                Console.Write("Enter task: ");
                string title = ValidInput();
                await service.AddTaskAsync(title);
            }
            else if (choice == "2")
            {
                await service.ShowTasksAsync();
            }
            else if (choice == "3")
            {
                Console.Write("Enter task name: ");
                string title = ValidInput();
                await service.FinishTaskAsync(title);
            }
            else if (choice == "4")
            {
                await service.ShowFinishedTasksAsync();
            }
            else if (choice == "5")
            {
                running = false;
                Console.WriteLine("Goodbye!");
            }
            else
            {
                Console.WriteLine("Wrong choice.");
            }
        }
    }

    static string ValidInput()
    {
        string input = Console.ReadLine() ?? "";

        while (input.Trim() == "")
        {
            Console.WriteLine("Input cannot be empty. Try again:");
            input = Console.ReadLine() ?? "";
        }

        return input.Trim();
    }
}
