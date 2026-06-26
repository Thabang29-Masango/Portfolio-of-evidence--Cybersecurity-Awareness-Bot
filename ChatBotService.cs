using CyberSecurityAwarenessBotGUI.Models;
using System;
using System.Collections.Generic;
using System.Drawing.Text;
using System.Text;

namespace CyberSecurityAwarenessBotGUI.Services
{
    public class ChatBotService
    {
        private ResponseService responseService;
        private SentimentService sentimentService;
        private ActivityLogService activityLogService;
        private MemoryService memoryService;
        private QuizService quizService;
        private NlpService nlpService;
        private TaskService taskService;


        public ChatBotService()
        {
            responseService = new ResponseService();
            sentimentService = new SentimentService();
            activityLogService = new ActivityLogService();
            memoryService = new MemoryService();
            quizService = new QuizService();
            nlpService = new NlpService();
            taskService = new TaskService();
        }

        private int ExtractNumber(string input)
        {
            string number = "";

            foreach (char character in input)
            {
                if (char.IsDigit(character))
                {
                    number += character;
                }
            }

            if (number == "")
            {
                return 0;
            }

            return int.Parse(number);
        }

        public string GetReply(string input, userProfile user)
        {
            string lowerInput = input.ToLower();
            string intent = nlpService.DetectIntent(lowerInput);

            if (intent == "view_tasks")
            {
                activityLogService.AddActivity("Viewed cybersecurity tasks");
                return taskService.ViewTasks();
            }

            if (intent == "add_task")
            {
                string title = input;

                title = title.Replace("add task", "").Trim();
                title = title.Replace("Add task", "").Trim();
                title = title.Replace("remind me to", "").Trim();
                title = title.Replace("Remind me to", "").Trim();

                DateTime? reminderDate = null;

                if (lowerInput.Contains("tomorrow"))
                {
                    reminderDate = DateTime.Now.AddDays(1);
                    title = title.Replace("tomorrow", "").Trim();
                }
                else if (lowerInput.Contains("in 3 days"))
                {
                    reminderDate = DateTime.Now.AddDays(3);
                    title = title.Replace("in 3 days", "").Trim();
                }
                else if (lowerInput.Contains("in 7 days"))
                {
                    reminderDate = DateTime.Now.AddDays(7);
                    title = title.Replace("in 7 days", "").Trim();
                }

                if (string.IsNullOrWhiteSpace(title))
                {
                    return "Please type the task you want to add. Example: Add task enable two-factor authentication tomorrow.";
                }

                string description = "Cybersecurity task: " + title;

                activityLogService.AddActivity("Task added: " + title);

                return taskService.AddTask(title, description, reminderDate);
            }

            if (quizService.IsQuizActive())
            {
                activityLogService.AddActivity("Quiz answer submitted: " + input);
                return quizService.CheckAnswer(input);
            }

            if (intent == "start_quiz")
            {
                activityLogService.AddActivity("Cybersecurity quize started using NLP command");
                return quizService.StartQuiz();
            }


            if (intent == "activity_log")
            {
                activityLogService.AddActivity("Activity log viewes");
                return activityLogService.GetRecentActivities();
            }

            if (intent == "complete_task")
            {
                int id = ExtractNumber(lowerInput);

                if (id == 0)
                {
                    return "Please include the task ID. Example: complete task 1";
                }

                activityLogService.AddActivity("Task completed: " + id);
                return taskService.CompleteTask(id);
            }

            if (intent == "delete_task")
            {
                int id = ExtractNumber(lowerInput);

                if (id == 0)
                {
                    return "Please include the task ID. Example: delete task 1";
                }

                activityLogService.AddActivity("Task deleted: " + id);
                return taskService.DeleteTask(id);
            }

            string sentiment = sentimentService.DetectSentiment(lowerInput);
            string supportMessage = sentimentService.GetSupportMessage(sentiment);

            if (lowerInput == "bye" || lowerInput == "exit" || lowerInput == "goodbye")
            {
                return "Goodbye " + user.Name + "! Stay safe online and remember to think before you click.";
            }

            if (lowerInput.Contains("my name is"))
            {
                string name = input.Substring(lowerInput.IndexOf("my name is") + 10).Trim();

                if (string.IsNullOrWhiteSpace(name))
                {
                    return "Please type your name after saying: my name is";
                }

                user.Name = name;
                return "Nice to meet you, " + user.Name + "! What cybersecurity topic are you interested in?";
            }

            if (lowerInput.Contains("how are you"))
            {
                return "I'm doing well, " + user.Name + ". I'm ready to help you learn about cybersecurity.";
            }

            if (lowerInput.Contains("purpose") || lowerInput.Contains("what do you do"))
            {
                return "My purpose is to educate South African citizens about cybersecurity threats like phishing, scams, weak passwords, malware, and suspicious links.";
            }

            if (lowerInput.Contains("what can i ask") || lowerInput.Contains("help"))
            {
                return "You can ask me about passwords, phishing, privacy, scams, malware, OTPs, online banking, and safe browsing.";
            }

            if (lowerInput.Contains("i am interested in") || lowerInput.Contains("i'm interested in"))
            {
                string topic = responseService.DetectTopic(lowerInput);

                if (topic != "")
                {
                    memoryService.SaveFavouriteTopic(user, topic);
                    memoryService.SaveLastTopic(user, topic);

                    return "Great, " + user.Name + "! I will remember that you are interested in " + topic + ". "
                           + responseService.GetRandomResponse(topic);
                }

                return "That sounds interesting. Please tell me if your topic is password, phishing, privacy, scam, malware, banking, OTP, or safe browsing.";
            }

            if (lowerInput.Contains("my favourite") || lowerInput.Contains("my favorite") || lowerInput.Contains("remember"))
            {
                string topic = responseService.DetectTopic(lowerInput);

                if (topic != "")
                {
                    memoryService.SaveFavouriteTopic(user, topic);
                    memoryService.SaveLastTopic(user, topic);

                    return "Noted, " + user.Name + ". I will remember that your favourite cybersecurity topic is " + topic + ".";
                }
            }

            if (lowerInput.Contains("what is my favourite") || lowerInput.Contains("what is my favorite"))
            {
                string favouriteTopic = memoryService.GetFavouriteTopic(user);

                if (favouriteTopic != "")
                {
                    return "Your favourite cybersecurity topic is " + favouriteTopic + ".";
                }

                return "I do not know your favourite topic yet. You can say: I am interested in privacy.";
            }

            if (lowerInput.Contains("tell me more") || lowerInput.Contains("explain more") || lowerInput.Contains("another tip"))
            {
                string lastTopic = memoryService.GetLastTopic(user);

                if (lastTopic != "")
                {
                    return responseService.GetRandomResponse(lastTopic);
                }

                string favouriteTopic = memoryService.GetFavouriteTopic(user);

                if (favouriteTopic != "")
                {
                    return "Since you are interested in " + favouriteTopic + ", here is another tip: "
                           + responseService.GetRandomResponse(favouriteTopic);
                }

                return "Sure. Please first ask me about a topic like phishing, passwords, privacy, scams, or malware.";
            }

            string detectedTopic = responseService.DetectTopic(lowerInput);

            if (detectedTopic != "")
            {
                memoryService.SaveLastTopic(user, detectedTopic);
                activityLogService.AddActivity("Cybersecurity topic discussed: " + detectedTopic);
                return supportMessage + responseService.GetRandomResponse(detectedTopic);
            }

            return "I'm not sure I understand. Can you try rephrasing? You can ask about passwords, phishing, privacy, scams, malware, OTPs, banking, or safe browsing.";
        }
    }
}

