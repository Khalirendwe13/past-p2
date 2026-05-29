
using System.Media;
using System;
using System.IO;
using System.Linq;
using System.Media;
using System.Threading.Tasks;

namespace CyberGuardBot
{
    public class ChatBot
    {
        private readonly ResponseSystem responseSystem;
        private readonly SentimentAnalyzer sentimentAnalyzer;
        private readonly MemoryManager memory;

        private string currentTopic = "";

        public delegate void MessageLogger(string message);

        public MessageLogger Logger;

        // Public access to memory
        public MemoryManager Memory => memory;

        public ChatBot()
        {
            responseSystem = new ResponseSystem();

            sentimentAnalyzer = new SentimentAnalyzer();

            memory = new MemoryManager();

            // Play greeting audio
            PlayVoiceGreeting();
        }

        public async Task<string> ProcessMessage(string input)
        {
            return await Task.Run(() =>
            {
                if (string.IsNullOrWhiteSpace(input))
                {
                    return "Please enter a question.";
                }

                string cleaned = input.ToLower();

                Logger?.Invoke(cleaned);

                // ===============================
                // STORE USER NAME
                // ===============================

                if (cleaned.Contains("my name is"))
                {
                    string[] parts = cleaned.Split(' ');

                    memory.UserName = parts.Last();

                    return $"Nice to meet you, {memory.UserName}! I'll remember your name.";
                }

                // ===============================
                // STORE FAVOURITE TOPIC
                // ===============================

                if (cleaned.Contains("i'm interested in password") ||
                    cleaned.Contains("interested in password"))
                {
                    memory.FavouriteTopic = "Password Safety";

                    return "Great! I'll remember that password safety is your favourite topic.";
                }

                if (cleaned.Contains("i'm interested in privacy") ||
                    cleaned.Contains("interested in privacy"))
                {
                    memory.FavouriteTopic = "Privacy";

                    return "Great! I'll remember that privacy is your favourite topic.";
                }

                if (cleaned.Contains("i'm interested in phishing") ||
                    cleaned.Contains("interested in phishing"))
                {
                    memory.FavouriteTopic = "Phishing";

                    return "Great! I'll remember that phishing awareness is your favourite topic.";
                }

                // ===============================
                // CONVERSATION FLOW
                // ===============================

                if (cleaned.Contains("another tip") ||
                    cleaned.Contains("tell me more") ||
                    cleaned.Contains("explain more"))
                {
                    return responseSystem.GetAnotherTip(currentTopic);
                }

                // ===============================
                // SENTIMENT DETECTION
                // ===============================

                string sentiment =
                    sentimentAnalyzer.DetectSentiment(cleaned);

                // ===============================
                // DETECT & STORE LAST TOPIC
                // ===============================

                string topic =
                    responseSystem.DetectTopic(cleaned);

                if (!string.IsNullOrEmpty(topic))
                {
                    currentTopic = topic;

                    memory.LastTopic = topic;
                }

                // ===============================
                // GENERATE RESPONSE
                // ===============================

                string response =
                    responseSystem.GetResponse(cleaned);

                // ===============================
                // SENTIMENT RESPONSES
                // ===============================

                if (sentiment == "worried")
                {
                    response =
                        "It is understandable to feel worried about cybersecurity threats.\n\n"
                        + response;
                }

                if (sentiment == "frustrated")
                {
                    response =
                        "Cybersecurity can sometimes feel overwhelming.\n\n"
                        + response;
                }

                if (sentiment == "curious")
                {
                    response =
                        "I'm glad you're curious about cybersecurity.\n\n"
                        + response;
                }

                // ===============================
                // USE MEMORY LATER
                // ===============================

                if (!string.IsNullOrEmpty(memory.FavouriteTopic))
                {
                    response +=
                        $"\n\nSince you are interested in {memory.FavouriteTopic}, this advice may help you even more.";
                }

                return response;
            });
        }

        // ===============================
        // SAVE CHAT LOG
        // ===============================

        public void SaveChatLog(string message)
        {
            File.AppendAllText(
                "ChatLog.txt",
                DateTime.Now +
                " : " +
                message +
                Environment.NewLine);
        }

        // ===============================
        // PLAY VOICE GREETING
        // ===============================

        public void PlayVoiceGreeting()
        {
            try
            {
                string[] candidateDirs = new[]
                {
                    AppDomain.CurrentDomain.BaseDirectory,

                    Environment.CurrentDirectory,

                    Path.Combine(
                        AppDomain.CurrentDomain.BaseDirectory,
                        "resources")
                };

                string found = null;

                foreach (var dir in candidateDirs)
                {
                    if (!Directory.Exists(dir))
                        continue;

                    found = Directory
                        .EnumerateFiles(dir, "greeting*wav")
                        .FirstOrDefault();

                    if (found != null)
                        break;
                }

                if (found != null)
                {
                    using (var player = new SoundPlayer(found))
                    {
                        player.Load();

                        player.Play();
                    }
                }
            }
            catch
            {
                // Prevent crashes if audio fails
            }
        }
    }
}




