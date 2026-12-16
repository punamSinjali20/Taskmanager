using System;
using System.Collections.Generic;
using System.Text;
using Taskmanager.Models;

namespace Taskmanager
{
    public class TaskItem
    {
        public int TaskId { get; set; }
        public string Title { get; set; } = string.Empty;//property starts with an empty text value
        public DateTime DueDate {  get; set; }
        public Priority Priority { get; set; }
        public Status Status {  get; set; }
        public string Assignee { get; set; } = string.Empty;
        public string Description {  get; set; } = string.Empty;
    }
}
