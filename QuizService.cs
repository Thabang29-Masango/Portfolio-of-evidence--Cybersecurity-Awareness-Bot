using CyberSecurityAwarenessBotGUI.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CyberSecurityAwarenessBotGUI.Services
{
    public class QuizService
    {
        private List<QuizQuestion> questions;
        private int currentQuestionIndex;
        private int score;
        private bool quizActive;

        public QuizService()
        {
            questions = new List<QuizQuestion>();
            currentQuestionIndex = 0;
            score = 0;
            quizActive = false;

            LoadQuestions();
        }

        private void LoadQuestions()
        {
            questions.Add(new QuizQuestion
            {
                Question = "What should you do if you receive an email asking for your password?",
                Options = new List<string>
                {
                    "A) Reply with your password",
                    "B) Delete the email only",
                    "C) Report the email as phishing",
                    "D) Forward it to friends"
                },
                CorrectAnswer = "C",
                Explanation = "Reporting phishing emails helps protect other users from scams."
            });

            questions.Add(new QuizQuestion
            {
                Question = "True or False: You should share your OTP with a bank consultant.",
                Options = new List<string>
                {
                    "A) True",
                    "B) False"
                },
                CorrectAnswer = "B",
                Explanation = "You should never share your OTP with anyone."
            });

            questions.Add(new QuizQuestion
            {
                Question = "Which password is the strongest?",
                Options = new List<string>
                {
                    "A) 123456",
                    "B) password",
                    "C) Thabang2005",
                    "D) Blue!River#92Safe"
                },
                CorrectAnswer = "D",
                Explanation = "A strong password uses a mix of words, symbols, numbers, and is hard to guess."
            });

            questions.Add(new QuizQuestion
            {
                Question = "What does phishing usually try to steal?",
                Options = new List<string>
                {
                    "A) Personal information",
                    "B) Internet speed",
                    "C) Screen brightness",
                    "D) Keyboard settings"
                },
                CorrectAnswer = "A",
                Explanation = "Phishing is used to steal private information such as passwords or banking details."
            });

            questions.Add(new QuizQuestion
            {
                Question = "True or False: Public Wi-Fi is always safe for online banking.",
                Options = new List<string>
                {
                    "A) True",
                    "B) False"
                },
                CorrectAnswer = "B",
                Explanation = "Public Wi-Fi can be unsafe, so avoid online banking on unsecured networks."
            });

            questions.Add(new QuizQuestion
            {
                Question = "What should you do before clicking a link?",
                Options = new List<string>
                {
                    "A) Check if the link looks safe",
                    "B) Click quickly",
                    "C) Share it first",
                    "D) Ignore the sender"
                },
                CorrectAnswer = "A",
                Explanation = "Always check links before clicking because attackers can use fake websites."
            });

            questions.Add(new QuizQuestion
            {
                Question = "What is malware?",
                Options = new List<string>
                {
                    "A) Helpful software",
                    "B) Harmful software",
                    "C) A strong password",
                    "D) A Wi-Fi network"
                },
                CorrectAnswer = "B",
                Explanation = "Malware is harmful software that can damage your device or steal information."
            });

            questions.Add(new QuizQuestion
            {
                Question = "True or False: Two-factor authentication adds extra account protection.",
                Options = new List<string>
                {
                    "A) True",
                    "B) False"
                },
                CorrectAnswer = "A",
                Explanation = "Two-factor authentication adds another security step after your password."
            });

            questions.Add(new QuizQuestion
            {
                Question = "What should you do if a message says you won a prize but asks for money first?",
                Options = new List<string>
                {
                    "A) Pay quickly",
                    "B) Send your banking details",
                    "C) Treat it as a possible scam",
                    "D) Share your OTP"
                },
                CorrectAnswer = "C",
                Explanation = "Prize messages asking for money first are often scams."
            });

            questions.Add(new QuizQuestion
            {
                Question = "Which information should you avoid posting publicly?",
                Options = new List<string>
                {
                    "A) Favourite colour",
                    "B) ID number",
                    "C) Favourite movie",
                    "D) Music taste"
                },
                CorrectAnswer = "B",
                Explanation = "Your ID number is sensitive personal information and should be protected."
            });

            questions.Add(new QuizQuestion
            {
                Question = "True or False: Software updates can fix security weaknesses.",
                Options = new List<string>
                {
                    "A) True",
                    "B) False"
                },
                CorrectAnswer = "A",
                Explanation = "Updates often fix security vulnerabilities."
            });
        }

        public string StartQuiz()
        {
            currentQuestionIndex = 0;
            score = 0;
            quizActive = true;

            return GetCurrentQuestion();
        }

        public bool IsQuizActive()
        {
            return quizActive;
        }

        public string CheckAnswer(string answer)
        {
            if (!quizActive)
            {
                return "The quiz has not started yet. Type 'start quiz' to begin.";
            }

            QuizQuestion currentQuestion = questions[currentQuestionIndex];

            string response;

            if (answer.ToUpper().Trim() == currentQuestion.CorrectAnswer)
            {
                score++;
                response = "Correct! " + currentQuestion.Explanation + "\n\n";
            }
            else
            {
                response = "Incorrect. The correct answer is " + currentQuestion.CorrectAnswer + ". "
                           + currentQuestion.Explanation + "\n\n";
            }

            currentQuestionIndex++;

            if (currentQuestionIndex >= questions.Count)
            {
                quizActive = false;

                response += "Quiz completed!\n";
                response += "Your final score is " + score + " out of " + questions.Count + ".\n";

                if (score >= 9)
                {
                    response += "Great job! You're a cybersecurity pro.";
                }
                else if (score >= 6)
                {
                    response += "Good effort! You understand many cybersecurity basics.";
                }
                else
                {
                    response += "Keep learning to stay safe online.";
                }

                return response;
            }

            response += GetCurrentQuestion();
            return response;
        }

        private string GetCurrentQuestion()
        {
            QuizQuestion question = questions[currentQuestionIndex];

            string text = "Question " + (currentQuestionIndex + 1) + " of " + questions.Count + "\n";
            text += question.Question + "\n";

            foreach (string option in question.Options)
            {
                text += option + "\n";
            }

            text += "Type A, B, C, or D as your answer.";

            return text;
        }
    }
}

