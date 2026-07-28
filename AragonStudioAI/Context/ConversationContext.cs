using System.Collections.Generic;
using AragonStudioAI.Domain.ValueObjects;

namespace AragonStudioAI.Context
{
    public class ConversationContext
    {
        public List<ChatMessage> Messages { get; set; } = new();
        public string CurrentConversationId { get; set; } = string.Empty;
        public string CurrentProvider { get; set; } = "DeepSeek";
        public int MessageCount => Messages.Count;
    }
}