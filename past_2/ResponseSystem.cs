using System;
using System.Collections.Generic;

namespace CyberGuardBot
{
    public class ResponseSystem
    {
        private readonly Dictionary<string, List<string>> responses;

        private readonly Random rand = new Random();

        public ResponseSystem()
        {
            responses = new Dictionary<string, List<string>>
            {
                ["password"] = new List<string>
                {
                    "Use strong passwords with letters, numbers, and symbols.",
                    "Never reuse passwords across multiple websites.",
                    "Use a password manager for better protection.",
                    "Create passwords with at least 12 characters."
                },

                ["phishing"] = new List<string>
                {
                    "Do not click suspicious links in emails.",
                    "Always verify the sender email address.",
                    "Phishing scams often pretend to be banks or companies.",
                    "Avoid downloading unknown email attachments."
                },

                ["privacy"] = new List<string>
                {
                    "Review your privacy settings regularly.",
                    "Avoid oversharing personal information online.",
                    "Enable two-factor authentication for accounts.",
                    "Use secure websites with HTTPS."
                },

                ["scam"] = new List<string>
                {
                    "Scammers often create urgency to pressure victims.",
                    "Never share banking details with strangers.",
                    "Verify suspicious messages before responding.",
                    "Be careful of offers that seem too good to be true."
                },

                ["malware"] = new List<string>
                {
                    "Keep your antivirus software updated.",
                    "Avoid downloading software from unknown websites.",
                    "Scan USB devices before opening files.",
                    "Update your operating system regularly."
                },

                ["safe browsing"] = new List<string>
                {
                    "Always look for HTTPS in websites.",
                    "Avoid public WiFi for sensitive transactions.",
                    "Do not download files from unknown websites.",
                    "Keep your browser updated."
                }
            };
        }

        public string GetResponse(string input)
        {
            foreach (var key in responses.Keys)
            {
                if (input.Contains(key))
                {
                    var options = responses[key];

                    return options[rand.Next(options.Count)];
                }
            }

            return "I'm not sure I understand. Can you try rephrasing?";
        }

        public string GetAnotherTip(string topic)
        {
            if (responses.ContainsKey(topic))
            {
                var options = responses[topic];

                return "Here is another tip:\n\n" +
                       options[rand.Next(options.Count)];
            }

            return "Please mention a cybersecurity topic first.";
        }

        public string DetectTopic(string input)
        {
            foreach (var key in responses.Keys)
            {
                if (input.Contains(key))
                {
                    return key;
                }
            }

            return "";
        }

        public System.Collections.Generic.IEnumerable<string> GetTopics()
        {
            return responses.Keys;
        }
    }
}





