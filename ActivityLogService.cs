using System;
using System.Collections.Generic;
using System.Text;

namespace CyberSecurityAwarenessBotGUI.Services
{
    public class ActivityLogService
    {
        private List<string> activities = new List<string>();

        public void AddActivity(string action)
        {
            string logEntry = DateTime.Now.ToString("HH:mm") + "- " + action; 
                activities.Add(logEntry);
        }

        public string GetRecentActivities()
        {
            if (activities.Count == 0)
            {
                return "No activities have been recorded yet.";
            }

            List<string> recentActivities = activities.TakeLast(10).ToList();

            string result = "Here is a summary of recent actions:\n";

            int number = 1;

            foreach (string activity in recentActivities)
            {
                result += number + ". " + activity + "\n";
                number++;
            }
            return result;

        }
    }
}
