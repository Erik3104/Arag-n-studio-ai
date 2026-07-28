using System.Threading.Tasks;

namespace AragonStudioAI.AI.ToolCalling
{
    public interface ITool
    {
        string Name { get; }
        string Description { get; }
        bool RequiresApproval { get; }
        Task<ToolResult> ExecuteAsync(ToolContext context, object? parameters = null);
    }
}