using System.Windows;

namespace CybersecurityChatbot
{
    public partial class MainWindow : Window
    {
        // Create ChatBot object
        private ChatBot chatbot;

        // Create AudioPlayer object
        private AudioPlayer audio;

        public MainWindow()
        {
            InitializeComponent();

            // Create chatbot object
            chatbot = new ChatBot();

            // Create audio object
            audio = new AudioPlayer();

            // Play greeting audio
            audio.PlayGreeting();

            // Connect button click event
            SendButton.Click += SendButton_Click;
        }

        // Runs when Send button is clicked
        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            // Get user message
            string userMessage = UserInput.Text;

            // Send message to chatbot
            string botResponse = chatbot.ProcessInput(userMessage);

            // Display chat
            ChatDisplay.Text += "You: " + userMessage + "\n";
            ChatDisplay.Text += "Bot: " + botResponse + "\n\n";

            // Clear textbox
            UserInput.Clear();
        }
    }
}