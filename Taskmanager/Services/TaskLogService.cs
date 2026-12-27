using System;
using System.Collections.Generic;
using System.Text;
using System;
using System.IO;

namespace Taskmanager.Services
{
    public class TaskLogService
    {
        public void LogActivity(string message)
        {
            string dataFolder = Path.GetFullPath(
            Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Data")
            );

            string filePath = Path.Combine(dataFolder, "task_log.txt");
            Directory.CreateDirectory(dataFolder);
            string logeEntry = $"{DateTime.Now}: {message}";
            File.AppendAllText(filePath, logeEntry + Environment.NewLine);

        }
    }
}
