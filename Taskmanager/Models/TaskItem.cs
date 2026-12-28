using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Taskmanager.Models
{
    [JsonDerivedType(typeof(ProjectTask),"project")]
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
        public DateTime dueDate;
        public DateTime DueDate
        {
            get { return dueDate; }
            set
            {
                if(value==DateTime.MinValue)
                {
                    throw new ArgumentException("Due date is required");
                }
                dueDate = value;
            }
        }
        private Priority priority;
        public Priority Priority
        {
            get { return priority; }
            set
            {
                if(!Enum.IsDefined(typeof(Priority),value))
                {
                    throw new ArgumentException("Invalid task priority");
                }
                priority = value;
            }
        }
        private Status status;
        public Status Status
        {
            get { return status; }
            set
            {
                if(!Enum.IsDefined(typeof(Status),value))
                {
                    throw new ArgumentException("Invalid task status.");
                }
                status = value;
            }
        }
        private string assignee = string.Empty;
        public string Assignee
        {
            get { return assignee; }
            set
            {
                if(string.IsNullOrWhiteSpace (value))
                {
                    throw new ArgumentException("Assignee cannot be empty.");
                }
                assignee= value;
            }
        }
        private string description = string.Empty;
        public string Description
        {
            get { return description; }
            set
            {
                description = value ?? string.Empty;
            }
        }
        public virtual void DisplayTaskType()
        {
            Console.WriteLine("Task Type: General Task");
        }
    }
}
