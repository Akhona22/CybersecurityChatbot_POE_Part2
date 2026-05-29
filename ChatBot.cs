namespace CybersecurityChatbot
{
    public class ChatBot
    {
        // Create helper objects
        private KeywordResponder responder;
        private SentimentDetector sentiment;
        private MemoryStore memory;

        // Stores last discussed topic
        private string lastTopic;

        // Constructor
        public ChatBot()
        {
            responder = new KeywordResponder();
            sentiment = new SentimentDetector();
            memory = new MemoryStore();
        }

        // Main chatbot method
        public string ProcessInput(string input)
        {
            // Validate empty input
            if (string.IsNullOrWhiteSpace(input))
            {
                return "Please enter a message.";
            }

            input = input.ToLower();

            // Save user name
            if (input.StartsWith("my name is "))
            {
                memory.UserName = input.Replace("my name is ", "");

                return "Nice to meet you, " + memory.UserName + "!";
            }

            // Detect cybersecurity topics
            if (input.Contains("phishing"))
            {
                memory.FavouriteTopic = "phishing";
                lastTopic = "phishing";
            }

            if (input.Contains("password"))
            {
                memory.FavouriteTopic = "password safety";
                lastTopic = "password";
            }

            if (input.Contains("privacy"))
            {
                lastTopic = "privacy";
            }

            if (input.Contains("malware"))
            {
                lastTopic = "malware";
            }

            // Follow-up conversation
            if (input.Contains("tell me more"))
            {
                if (lastTopic == "phishing")
                {
                    return "Phishing attacks often pretend to be banks, companies, or trusted websites.";
                }

                if (lastTopic == "password")
                {
                    return "Using multi-factor authentication improves password security.";
                }

                if (lastTopic == "privacy")
                {
                    return "Privacy protection includes controlling what information you share online.";
                }

                if (lastTopic == "malware")
                {
                    return "Malware can damage devices or steal sensitive information.";
                }

                return "Please mention a cybersecurity topic first.";
            }

            // Detect sentiment
            string mood = sentiment.DetectSentiment(input);

            // Sentiment responses
            if (mood == "worried")
            {
                return "It is okay to feel worried. Cybersecurity awareness helps keep you safe online.";
            }

            if (mood == "angry")
            {
                return "I understand your frustration. Online scams and threats can be stressful.";
            }

            if (mood == "curious")
            {
                return "Curiosity is great! Learning about cybersecurity helps protect your digital life.";
            }

            // Personalised recall
            if (input.Contains("what do you remember"))
            {
                return "Your name is " + memory.UserName +
                       " and your favourite topic is " +
                       memory.FavouriteTopic + ".";
            }

            // Normal keyword response
            return responder.GetResponse(input);
        }
    }
}