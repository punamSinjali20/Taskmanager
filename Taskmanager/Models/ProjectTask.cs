using System;
using System.Collections.Generic;
using System.Text;

namespace Taskmanager.Models
{
    public class ProjectTask:TaskItem
    {
        public ProjectTask(int taskId):base(taskId)
        { }
        public string ProjectName { get; set; } = string.Empty;
        public void DisplayProjectName()
        {
            Console.WriteLine($"Project:{ProjectName}");
        }
        public override void DisplayTaskType()
        {
            Console.WriteLine("Task Type: Project Task");
        }
    }
}
