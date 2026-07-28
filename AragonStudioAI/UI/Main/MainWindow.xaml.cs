using AragonStudioAI.AI.Services;
using AragonStudioAI.Domain.ValueObjects;
using Autodesk.Revit.UI;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace AragonStudioAI.UI.Main
{
    public partial class MainWindow : UserControl, IDockablePaneProvider
    {
        private readonly ChatService _chatService;
        private ObservableCollection<ChatMessage> _messages;

        public MainWindow(ChatService chatService)
        {
            InitializeComponent();
            _chatService = chatService;

            _messages = new ObservableCollection<ChatMessage>();
            MessagesListBox.ItemsSource = _messages;

            // Mensaje de bienvenida
            _messages.Add(new ChatMessage
            {
                Role = "Asistente",
                Content = "👋 ¡Hola! Soy **Aragón AI**. Estoy conectado a Revit y listo para ayudarte.\n\n" +
                          "Puedes preguntarme cosas como:\n" +
                          "• ¿Qué proyecto tengo abierto?\n" +
                          "• ¿En qué vista estoy?\n" +
                          "• ¿Qué elementos tengo seleccionados?\n" +
                          "• ¿Cuántos muros hay en el proyecto?"
            });
        }

        public void SetupDockablePane(DockablePaneProviderData data)
        {
            data.FrameworkElement = this;
            data.InitialState = new DockablePaneState
            {
                DockPosition = DockPosition.Right
            };
        }

        private async void SendButton_Click(object sender, RoutedEventArgs e)
        {
            await SendMessage();
        }

        private async void UserInputTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                e.Handled = true;
                await SendMessage();
            }
        }

        private async Task SendMessage()
        {
            string text = UserInputTextBox.Text.Trim();
            if (string.IsNullOrEmpty(text)) return;

            _messages.Add(new ChatMessage
            {
                Role = "Usuario",
                Content = text
            });
            UserInputTextBox.Clear();
            SendButton.IsEnabled = false;

            try
            {
                var reply = await _chatService.SendUserMessageAsync(text);
                _messages.Add(new ChatMessage
                {
                    Role = "Asistente",
                    Content = reply
                });
            }
            catch (Exception ex)
            {
                _messages.Add(new ChatMessage
                {
                    Role = "Sistema",
                    Content = $"❌ Error: {ex.Message}"
                });
            }
            finally
            {
                SendButton.IsEnabled = true;
                UserInputTextBox.Focus();
            }
        }
    }
}