using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CyberGuardBot
{
    public partial class MainForm : Form
    {
        private readonly ChatBot bot;

        public MainForm()
        {
            InitializeComponent();

            bot = new ChatBot();

            bot.Logger = SaveMessage;

            txtInput.KeyDown += TxtInput_KeyDown;

            // Populate topics list
            try
            {
                var resp = new ResponseSystem();
                lstTopics.Items.Clear();
                foreach (var topic in resp.GetTopics())
                {
                    lstTopics.Items.Add(topic);
                }
                lstTopics.DoubleClick += LstTopics_DoubleClick;
            }
            catch
            {
                // ignore if topics can't be loaded
            }

            // Refresh memory display labels
            UpdateMemoryDisplay();

            // ASCII Art
            rtbChat.SelectionColor = Color.Lime;

            rtbChat.AppendText(
@"  ██████╗██╗   ██╗██████╗ ███████╗██████╗
 ██╔════╝╚██╗ ██╔╝██╔══██╗██╔════╝██╔══██╗
 ██║      ╚████╔╝ ██████╔╝█████╗  ██████╔╝
 ██║       ╚██╔╝  ██╔══██╗██╔══╝  ██╔══██╗
 ╚██████╗   ██║   ██████╔╝███████╗██║  ██║
  ╚═════╝   ╚═╝   ╚═════╝ ╚══════╝╚═╝  ╚═╝

");

            AppendBotMessage("Welcome to CyberGuard 🔐");
            AppendBotMessage("Ask me about passwords, phishing, scams, malware, privacy, or safe browsing.");
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            string input = txtInput.Text.Trim();

            if (string.IsNullOrWhiteSpace(input))
            {
                MessageBox.Show("Please enter a message.");
                return;
            }

            AppendUserMessage(input);

            txtInput.Clear();

            string response = await bot.ProcessMessage(input);

            AppendBotMessage(response);
        }

        private void TxtInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnSend.PerformClick();
                e.SuppressKeyPress = true;
            }
        }

        private void LstTopics_DoubleClick(object? sender, EventArgs e)
        {
            if (lstTopics.SelectedItem is string topic)
            {
                txtInput.Text = topic;
                btnSend.PerformClick();
            }
        }

        private void AppendUserMessage(string message)
        {
            rtbChat.SelectionColor = Color.Cyan;

            rtbChat.AppendText(
                $"[{DateTime.Now:HH:mm}] You: {message}{Environment.NewLine}");

            rtbChat.SelectionStart = rtbChat.Text.Length;
            rtbChat.ScrollToCaret();
        }

        private void AppendBotMessage(string message)
        {
            rtbChat.SelectionColor = Color.Magenta;

            rtbChat.AppendText(
                $"[{DateTime.Now:HH:mm}] CyberGuard: {message}{Environment.NewLine}{Environment.NewLine}");

            rtbChat.SelectionStart = rtbChat.Text.Length;
            rtbChat.ScrollToCaret();
        }

        private void SaveMessage(string message)
        {
            System.IO.File.AppendAllText(
                "messages.txt",
                message + Environment.NewLine);
        }

        private void btnSaveName_Click(object sender, EventArgs e)
        {
            bot.Memory.UserName = txtName.Text; UpdateMemoryDisplay();
            AppendBotMessage($"Nice to meet you, {bot.Memory.UserName}!");
        }



        private void UpdateMemoryDisplay()
        {
            lblStoredName.Text = "Name: " + bot.Memory.UserName;
            lblFavouriteTopic.Text = "Favourite: " + bot.Memory.FavouriteTopic;
            lblLastTopic.Text = "Last Topic: " + bot.Memory.LastTopic;
        }

    }
}


