using CyberSecurityAwarenessBotGUI.Models;
using CyberSecurityAwarenessBotGUI.Services;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CyberSecurityAwarenessBotGUI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private userProfile user;
        private ChatBotService bot;
        private AudioService audioService;

        public MainWindow()
        {
            InitializeComponent();

            user = new userProfile();
            bot = new ChatBotService();
            audioService = new AudioService();

            AddBotMessage("Hello! Welcome to the Cybersecurity Awareness Bot.");
            AddBotMessage("Please tell me your name by typing: my name is [your name]");
            AddBotMessage("You can ask me about passwords, phishing, privacy, scams, malware, OTPs, banking, and safe browsing.");
            audioService.PlayWelcome();
        }

        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            ProcessInput();
        }

        private void InputBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                ProcessInput();
            }
        }

        private void ProcessInput()
        {
            string input = InputBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(input))
            {
                AddBotMessage("Please type something so I can assist you.");
                return;
            }

            AddUserMessage(input);
            InputBox.Clear();

            string response = bot.GetReply(input, user);
            AddBotMessage(response);
        }

        private void AddUserMessage(string message)
        {
            ChatBox.AppendText("You: " + message + "\n");
            ChatBox.ScrollToEnd();
        }

        private void AddBotMessage(string message)
        {
            ChatBox.AppendText("Bot: " + message + "\n\n");
            ChatBox.ScrollToEnd();
        }
        private void QuickTopic_Click(object sender, RoutedEventArgs e)
        {
            Button clickedButton = sender as Button;

            if (clickedButton != null)
            {
                InputBox.Text = clickedButton.Tag.ToString();
                ProcessInput();
            }
        }
    } 
}
    
