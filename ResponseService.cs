using System;
using System.Collections.Generic;
using System.Text;

namespace CyberSecurityAwarenessBotGUI.Services
{
    public class ResponseService
    {
        private Random random = new Random();

            private Dictionary<string, List<string>> responses = new Dictionary<string, List<string>>()
        {
            {
                "password",
                new List<string>()
                {
                    "Use strong, unique passwords for every account. Avoid using your name, birthday, or simple words.",
                    "A strong password should be long and hard to guess. A passphrase can also work well.",
                    "Never reuse the same password on different accounts because one hacked account can put others at risk."
                }
            },
            {
                "phishing",
                new List<string>()
                {
                    "Phishing messages often create panic or urgency. Always verify before clicking links.",
                    "Check the sender's email address carefully before opening links or attachments.",
                    "Do not enter your login details through links sent by email, SMS, or WhatsApp unless you are sure they are safe."
                }
            },
            {
                "privacy",
                new List<string>()
                {
                    "Protect your privacy by limiting the personal information you share online.",
                    "Review your social media privacy settings regularly.",
                    "Avoid posting sensitive information such as your ID number, home address, school details, or banking information."
                }
            },
            {
                "scam",
                new List<string>()
                {
                    "Scams often promise prizes, jobs, or money that sound too good to be true.",
                    "Never pay upfront fees for a job application, prize, or fake investment opportunity.",
                    "Be careful when someone asks for your OTP, banking details, or urgent payment."
                }
            },
            {
                "malware",
                new List<string>()
                {
                    "Malware is harmful software that can steal information or damage your device.",
                    "Avoid downloading files from unknown websites or suspicious links.",
                    "Keep your antivirus and operating system updated to protect against malware."
                }
            },
            {
                "safe browsing",
                new List<string>()
                {
                    "Only use trusted websites and check for HTTPS before entering personal details.",
                    "Avoid clicking pop-up adverts or downloading unknown files.",
                    "Be careful when using public Wi-Fi. Avoid online banking on unsecured networks."
                }
            },
            {
                "banking",
                new List<string>()
                {
                    "Your bank will never ask for your PIN, password, or OTP through SMS, email, or phone calls.",
                    "Always use your bank's official app or website instead of links sent to you.",
                    "If you suspect fraud, contact your bank immediately using the official number."
                }
            },
            {
                "otp",
                new List<string>()
                {
                    "Never share your OTP with anyone, even if they claim to work for your bank.",
                    "An OTP should only be used when you personally started the transaction.",
                    "If someone asks for your OTP, it is most likely a scam."
                }
            }
        };

            public string DetectTopic(string input)
            {
                input = input.ToLower();

                foreach (string topic in responses.Keys)
                {
                    if (input.Contains(topic))
                    {
                        return topic;
                    }
                }

                if (input.Contains("link") || input.Contains("website") || input.Contains("browser"))
                {
                    return "safe browsing";
                }

                if (input.Contains("fraud"))
                {
                    return "scam";
                }

                if (input.Contains("virus"))
                {
                    return "malware";
                }

                if (input.Contains("pin") || input.Contains("one time pin"))
                {
                    return "otp";
                }

                return "";
            }

            public string GetRandomResponse(string topic)
            {
                if (responses.ContainsKey(topic))
                {
                    List<string> topicResponses = responses[topic];
                    int index = random.Next(topicResponses.Count);
                    return topicResponses[index];
                }

               return "I do not have information on that topic yet.";
          }
      }
}

