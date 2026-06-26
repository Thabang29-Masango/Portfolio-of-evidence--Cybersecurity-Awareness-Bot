using System;
using System.Collections.Generic;
using System.Text;

namespace CyberSecurityAwarenessBotGUI.Services
{
    public class SentimentService
    {
        public string DetectSentiment(string input)
        {
            input = input.ToLower();

            if (input.Contains("worried") || input.Contains("scared") || input.Contains("afraid") || input.Contains("nervous"))
            {
                return "worried";
            }

            if (input.Contains("frustrated") || input.Contains("angry") || input.Contains("confused") || input.Contains("annoyed"))
            {
                return "frustrated";
            }

            if (input.Contains("curious") || input.Contains("interested") || input.Contains("want to know"))
            {
                return "curious";
            }
            return "neutral";
        }

        public string GetSupportMessage(string sentiment)
        {
            if (sentiment == "worried")
            {
                return "It's completely understandable to feel worried. ";
            }

            if (sentiment == "frustrated")
            {
                return "I understand this can be frustrating. Let's take it step by step. ";
            }

            if (sentiment == "curious")
            {
                return "Great question! Being curious about cybersecurity is a smart habit. ";
            }

            return "";
        }
    }
}

