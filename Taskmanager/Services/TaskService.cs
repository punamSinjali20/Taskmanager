using System;
using System.Collections.Generic;
using System.Text;
using Taskmanager.Interfaces;
using Taskmanager.Models;
using System.Linq;

namespace Taskmanager.Services
{
    public class TaskService : ITaskService
    {
        private List<TaskItem> tasks;
        public TaskService(List <TaskItem> tasks)
        {
            this.tasks = tasks;
        }

        public void AddTask(TaskItem task)
        {
            tasks.Add(task);
        }

        public void DeleteTask(int taskId)
        {
            TaskItem? task=tasks.FirstOrDefault(t=>t.TaskId==taskId);
            if (task != null)
            {
                tasks.Remove(task);
            }
        }

        public TaskItem? SearchTask(int taskId)
        {
            return tasks.FirstOrDefault(t=>t.TaskId==taskId);
        }
    }
}
