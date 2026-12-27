using System;
using System.Collections.Generic;
using System.Text;
using Taskmanager.Models;

namespace Taskmanager
{
    public class TaskItem
    {
        public TaskItem(int taskId)
        {
            TaskId = taskId;
        }
        public int TaskId { get; private set; }
        private string title = string.Empty;
        public string Title
        {
            get {  return title; }
            set
            {
                if(string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Task title cannot be empty.");
                }
                title = value;
            }
        }
        public DateTime DueDate {  get; set; }
        public Priority Priority { get; set; }
        public Status Status {  get; set; }
        public string Assignee { get; set; } = string.Empty;
        public string Description {  get; set; } = string.Empty;
    }
}
