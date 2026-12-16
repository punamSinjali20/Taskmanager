using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using Taskmanager.Models;

namespace Taskmanager
{
   class Program
    {
        static List<TaskItem> tasks = new List<TaskItem>();
        static int nextTaskId = 1;
        static void Main(string[] args)
        {
            bool running = true;
            while (running)
            {
                Console.WriteLine("====TASK & PROJECT TRACKER====");
                Console.WriteLine("1. Add Task");
                Console.WriteLine("2.View All Tasks");
                Console.WriteLine("3. Search Task");
                Console.WriteLine("4. Update Task");
                Console.WriteLine("5. Delete Task");
                Console.WriteLine("6. Exit");

                Console.Write("Enter your choice: ");
                if (int.TryParse(Console.ReadLine(), out int choice))
                {
                    switch (choice)
                    {
                        case 1:
                            AddTask();
                            break;
                        case 2:
                            ViewTasks();
                            break;
                        case 3:
                            Console.WriteLine("Search Task selected");
                            break;
                        case 4:
                            Console.WriteLine("Update Task selected");
                            break;
                        case 5:
                            Console.WriteLine("Delete Task selected");
                            break;
                        case 6:
                            running= false;
                            Console.WriteLine("Thank u. You have exited the system.");
                            break;
                        default:
                            Console.WriteLine("Invalid chpice.Try again.");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a number");
                }
            }
        }
        static void AddTask()
        {
            Console.Write("Enter task title: ");
            string title = Console.ReadLine();
            Console.Write("Enter due date (dd/MM/yyyy): ");
            DateTime dueDate = DateTime.ParseExact(
                Console.ReadLine(),
                "dd/MM/yyyy",
                CultureInfo.InvariantCulture
                );
            Console.WriteLine("Select Priority:");
            Console.WriteLine("1. Low");
            Console.WriteLine("2. Medium");
            Console.WriteLine("3. High");
            Console.Write("Enter priority: ");
            int priorityChoice =int.Parse(Console.ReadLine());
            Priority priority = (Priority)(priorityChoice - 1);
            TaskItem newTask=new TaskItem();
            newTask.TaskId = nextTaskId;
            nextTaskId++;
            newTask.Title = title;
            newTask.DueDate= dueDate;
            newTask.Priority = priority;
            tasks.Add(newTask);
            Console.WriteLine("Task added successfully!");
        }
        static void ViewTasks()
        {
            if(tasks.Count==0)
            {
                Console.WriteLine("No tasks available");
                return;
            }
            foreach(TaskItem task in tasks)
            {
                Console.WriteLine($"Task ID: {task.TaskId}");
                Console.WriteLine($"Due Date: {task.DueDate.ToString("dd/MM/yyyy")}");
                Console.WriteLine($"Title: {task.Title}");
                Console.WriteLine("-------------------------");
            }
        }
    }
}