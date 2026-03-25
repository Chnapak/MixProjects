using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        string oaiEndpoint = "https://XXXXXXXX.openai.azure.com/";
        string oaiKey = "";
        string oaiModelName = "gpt-chat";

        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnRun_Click(object sender, RoutedEventArgs e)
        {
            // Initialize the Azure OpenAI client
            OpenAIClient client = new OpenAIClient(new Uri(oaiEndpoint), new AzureKeyCredential(oaiKey));

            // Build completion options object
            ChatCompletionsOptions chatCompletionsOptions = new ChatCompletionsOptions()
            {
                Messages =
                {
                   new ChatMessage(ChatRole.System, "You are a helpful assistant. Summarize the following text in 60 words or less."),
                   new ChatMessage(ChatRole.User, txtInput.Text),
                },
                MaxTokens = 120,
                Temperature = 0.7f,
            };

            // Send request to Azure OpenAI model
            ChatCompletions response = client.GetChatCompletions(
                deploymentOrModelName: oaiModelName,
                chatCompletionsOptions);
            string completion = response.Choices[0].Message.Content;

            txtOutput.Text = completion;
        }
    }
}