using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using Taskmanager.Models;
using Taskmanager.Services;
using System.Linq;

namespace Taskmanager
{
   class Program
    {
        static List<TaskItem> tasks = new List<TaskItem>();
        static TaskService taskService = new TaskService(tasks);
        static int nextTaskId = 1;
        static TaskFileService fileService = new TaskFileService();
        static TaskLogService logService = new TaskLogService();

        static void Main(string[] args)
        {
            tasks = fileService.LoadTasks();
            taskService = new TaskService(tasks);
            nextTaskId = tasks.Count > 0 ? tasks.Max(t => t.TaskId) + 1 : 1;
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
                Console.WriteLine("7. Sort Tasks by Due Date");
                Console.WriteLine("8. Sort Tasks by Priority");
                Console.WriteLine("9. View Overdue Tasks");
                Console.WriteLine("10. View Upcoming Tasks");

                int choice;

                while (true)
                {
                    Console.Write("Enter your choice: ");

                    if (int.TryParse(Console.ReadLine(), out choice) &&
                        choice >= 1 && choice <= 10)
                    {
                        break;
                    }

                    Console.WriteLine("Invalid choice. Please select between 1 and 10.");
                }

                switch (choice)
                {
                    case 1:
                        AddTask();
                        fileService.SaveTasks(tasks);
                        break;
                    case 2:
                        ViewTasks();
                        break;
                    case 3:
                        SearchTask();
                        break;
                    case 4:
                        UpdateTask();
                        fileService.SaveTasks(tasks);
                        break;
                    case 5:
                        DeleteTask();
                        fileService.SaveTasks(tasks);
                        break;
                    case 6:
                        running = false;
                        Console.WriteLine("Thank u. You have exited the system.");
                        break;
                    case 7:
                        SortTasksByDueDate();
                        break;
                    case 8:
                        SortTasksByPriority();
                        break;
                    case 9:
                        ViewOverdueTasks();
                        break;
                    case 10:
                        ViewUpcomingTasks();
                        break;
                    default:
                        Console.WriteLine("Invalid chpice.Try again.");
                        break;
                }
            }
        }
        static void AddTask()
        {
            string title;
            while(true)
            {
                Console.Write("Enter task title: ");
                title = Console.ReadLine();
                if(!string.IsNullOrWhiteSpace(title))
                {
                    break;
                }
                Console.WriteLine("Title cannot be empty.Please try again.");
            }
            DateTime dueDate;

            while (true)
            {
                Console.Write("Enter due date (DD/MM/YYYY): ");
                string dateInput = Console.ReadLine();

                if (DateTime.TryParseExact(
                    dateInput,
                    "dd/MM/yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out dueDate))
                {
                    break;
                }

                Console.WriteLine("Invalid date. Please try again.");
            }
            int priorityChoice;
            while (true)
            {
                Console.WriteLine("Select Priority:");
                Console.WriteLine("1. Low");
                Console.WriteLine("2. Medium");
                Console.WriteLine("3. High");
                Console.Write("Enter priority: ");
                if (int.TryParse(Console.ReadLine(), out priorityChoice) &&
                    priorityChoice >= 1 && priorityChoice <= 3)
                {
                    break;
                }

                Console.WriteLine("Invalid priority. Please enter 1, 2 or 3.");
            }
            Priority priority = (Priority)(priorityChoice - 1);
            Console.Write("Enter assignee name: ");
            string assignee = Console.ReadLine();
            Console.Write("Enter task description: ");
            string description = Console.ReadLine();
            Console.Write("Enter project name: ");
            string projectName = Console.ReadLine() ?? string.Empty;
            ProjectTask newTask = new ProjectTask(nextTaskId);
            newTask.ProjectName = projectName;
            nextTaskId++;
            newTask.Title = title;
            newTask.DueDate= dueDate;
            newTask.Priority = priority;
            newTask.Assignee = assignee;
            newTask.Description = description;
            newTask.Status = Status.ToDo;
            taskService.AddTask(newTask);
            logService.LogActivity($"Task {newTask.TaskId} created: {newTask.Title}");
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
                Console.WriteLine($"Priority: {task.Priority}");
                Console.WriteLine($"Assignee: {task.Assignee}");
                Console.WriteLine($"Description: {task.Description}");
                Console.WriteLine($"Status: {task.Status}");
                if (task is ProjectTask projectTask)
                {
                    Console.WriteLine($"Project: {projectTask.ProjectName}");
                }
                task.DisplayTaskType();
                Console.WriteLine("-------------------------");
            }
        }
        static void UpdateTask()
        {
            int taskId;

            while (true)
            {
                Console.Write("Enter Task ID to update: ");

                if (int.TryParse(Console.ReadLine(), out taskId) && taskId > 0)
                {
                    break;
                }

                Console.WriteLine("Invalid Task ID. Please enter a positive number.");
            }

            TaskItem task=tasks.Find(t =>t.TaskId == taskId);
            if(task==null)
            {
                Console.WriteLine("Task not found");
                return;
            }
            int statusChoice;
            while (true)
            {
                Console.WriteLine("Select new status");
                Console.WriteLine("1. ToDO\n2. InProgress\n3.Done");
                Console.Write("Enter your choice: ");
                if (int.TryParse(Console.ReadLine(), out statusChoice) &&
                    statusChoice >= 1 && statusChoice <= 3)
                {
                    break;
                }

                Console.WriteLine("Invalid choice. Please select 1, 2 or 3.");
            }
            task.Status = (Status)(statusChoice - 1);
            logService.LogActivity($"Task {task.TaskId} status updated to {task.Status}");
            Console.WriteLine("Task status updated successfully!");

        }
        static void DeleteTask()
        {
            int taskId;

            while (true)
            {
                Console.Write("Enter Task ID to delete: ");

                if (int.TryParse(Console.ReadLine(), out taskId) && taskId > 0)
                {
                    break;
                }

                Console.WriteLine("Invalid Task ID. Please enter a positive number.");
            }
            TaskItem? task = taskService.SearchTask(taskId);
            if (task == null)
            {
                Console.WriteLine("Task not found");
                return;
            }
            taskService.DeleteTask(taskId); 
            Console.WriteLine("Task deleted successfully!");
        }
        static void SearchTask()
        {
            int taskId;

            while (true)
            {
                Console.Write("Enter Task ID to search: ");

                if (int.TryParse(Console.ReadLine(), out taskId) && taskId > 0)
                {
                    break;
                }

                Console.WriteLine("Invalid Task ID. Please enter a positive number.");
            }
            TaskItem? task = taskService.SearchTask(taskId);
            if (task==null)
            {
                Console.WriteLine("Task not found");
                return;
            }
            Console.WriteLine("Task Found!");
            Console.WriteLine($"Task ID: {task.TaskId}");
            Console.WriteLine($"Due Date: {task.DueDate:dd/MM/yyyy}");
            Console.WriteLine($"Priority: {task.Priority}");
            Console.WriteLine($"Assignee: {task.Assignee}");
            Console.WriteLine($"Description: {task.Description}");
            Console.WriteLine($"Status: {task.Status}");
        }
        static void SortTasksByDueDate()
        {
            if(tasks.Count ==0)
            {
                Console.WriteLine("No tasks available to sort");
                return;
            }
            tasks.Sort((a,b)=>a.DueDate.CompareTo(b.DueDate));
            Console.WriteLine("Tasks sorted by due date successfully");
            ViewTasks();
        }
        static void SortTasksByPriority()
        {
            if(tasks.Count==0)
            {
                Console.WriteLine("No tasks available to sort");
                return;
            }
            tasks.Sort((a,b)=>b.Priority.CompareTo(a.Priority));
            Console.WriteLine("Tasks sorted by priority successfully!");
            ViewTasks();
        }
        static void ViewOverdueTasks()
        {
            var overdueTasks = tasks.FindAll(t => t.DueDate < DateTime.Today && t.Status != Status.Done);
            if(overdueTasks.Count==0)
            {
                Console.WriteLine("No overdue tasks found.");
                return;
            }
            Console.WriteLine("====OVERDUE TASKS====");
            foreach (TaskItem task in overdueTasks)
            {
                Console.WriteLine($"Task ID: {task.TaskId}");
                Console.WriteLine($"Title: {task.Title}");
                Console.WriteLine($"Due Date: {task.DueDate:dd/MM/yyyy}");
                Console.WriteLine($"Status: {task.Status}");
                Console.WriteLine("-----------------------");
            }
        }
        static void ViewUpcomingTasks()
        {
            var upcomingTasks = tasks.FindAll(t =>
            t.DueDate >= DateTime.Today &&
            t.DueDate <= DateTime.Today.AddDays(7) &&
            t.Status != Status.Done);
            if(upcomingTasks.Count==0)
            {
                Console.WriteLine("No upcoming tasks found.");
                return;
            }
            Console.WriteLine("====UPCOMING TASKS=====");
            foreach(TaskItem task in upcomingTasks)
            {
                Console.WriteLine($"Task ID: {task.TaskId}");
                Console.WriteLine($"Title: {task.Title}");
                Console.WriteLine($"Due Date: {task.DueDate:dd/MM/yyyy}");
                Console.WriteLine($"Status: {task.Status}");
                Console.WriteLine("----------------------");
            }
        }
    }
}