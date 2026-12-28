using System;
using System.Collections.Generic;
using System.Text;
using Taskmanager.Models;

namespace Taskmanager.Interfaces
{
    public interface ITaskService
    {
        void AddTask(TaskItem task);
        void DeleteTask(int taskId);
        TaskItem? SearchTask(int taskId);
    }
}
