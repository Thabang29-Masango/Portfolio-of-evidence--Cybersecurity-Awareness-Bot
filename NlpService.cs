using System;
using System.Collections.Generic;
using System.Text;

namespace CyberSecurityAwarenessBotGUI.Services
{
    public class NlpService
    {
        public string DetectIntent(string input)
        {
            input = input.ToLower();

            if (input.Contains("add task") || input.Contains("new task") || input.Contains("create task"))
            {
                return "add_task";
            }

            if (input.Contains("remind me") || input.Contains("set reminder"))
            {
                return "add_task";
            }

            if (input.Contains("show task") || input.Contains("view task") || input.Contains("my tasks"))
            {
                return "view_tasks";
            }

            if (input.Contains("complete task") || input.Contains("mark task"))
            {
                return "complete_task";
            }

            if (input.Contains("delete task") || input.Contains("remove task"))
            {
                return "delete_task";
            }

            if (input.Contains("start quiz") || input.Contains("play quiz") || input.Contains("quiz"))
            {
                return "start_quiz";
            }

            if (input.Contains("activity log") || input.Contains("what have you done"))
            {
                return "activity_log";
            }

            return "chat";
        }
    }
}

