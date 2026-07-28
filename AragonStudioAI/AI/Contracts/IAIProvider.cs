using System.Collections.Generic;
using System.Threading.Tasks;
using AragonStudioAI.Domain.ValueObjects;

namespace AragonStudioAI.AI.Contracts
{
    public interface IAIProvider
    {
        Task<string> SendMessageAsync(List<ChatMessage> messages);
        string ProviderName { get; }
        bool IsAvailable { get; }
    }
}