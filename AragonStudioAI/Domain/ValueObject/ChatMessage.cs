namespace AragonStudioAI.Domain.ValueObjects
{
    public class ChatMessage
    {
        public string Role { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string DisplayText => $"{Role}: {Content}";
    }
}