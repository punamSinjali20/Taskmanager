using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Taskmanager.Models;
using System.Collections.Generic;
using Taskmanager.Services;
using System.IO;

namespace Taskmanager.Services
{
    public class TaskFileService
    {
        public void SaveTasks(List<TaskItem> tasks)
        {
            string dataFolder = Path.GetFullPath(
            Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Data")
            );

            string filePath = Path.Combine(dataFolder, "tasks.json");
            Directory.CreateDirectory(dataFolder);
            string json = JsonSerializer.Serialize(tasks, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
            Console.WriteLine("Task saved successfully!");
        }
        public List<TaskItem> LoadTasks()
        {
            string dataFolder = Path.GetFullPath(
            Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Data")
            );

            string filePath = Path.Combine(dataFolder, "tasks.json");
            if (!File.Exists(filePath))
            {
                return new List<TaskItem>();
            }
            try
            {
                string json = File.ReadAllText(filePath);
                List<TaskItem> loadedTasks = JsonSerializer.Deserialize<List<TaskItem>>(json)
                    ?? new List<TaskItem>();
                return loadedTasks;
            }
            catch(JsonException)
            {
                Console.WriteLine("Warning: The task file contains invalid data.");
                return new List<TaskItem>();
            }
            catch(IOException)
            {
                Console.WriteLine("Warning: Unable to read the task file.");
                return new List<TaskItem>();
            }
        }
    }
}
