using System.Threading.Tasks;

namespace AragonStudioAI.AI.ToolCalling
{
    public class ToolExecutor
    {
        private readonly ToolRegistry _toolRegistry;

        public ToolExecutor(ToolRegistry toolRegistry)
        {
            _toolRegistry = toolRegistry;
        }

        public async Task<ToolResult> ExecuteToolAsync(string toolName, ToolContext context, object? parameters = null)
        {
            var tool = _toolRegistry.GetTool(toolName);
            if (tool == null)
            {
                return new ToolResult
                {
                    Success = false,
                    Error = $"Herramienta '{toolName}' no encontrada."
                };
            }

            try
            {
                return await tool.ExecuteAsync(context, parameters);
            }
            catch (System.Exception ex)
            {
                return new ToolResult
                {
                    Success = false,
                    Error = $"Error ejecutando herramienta '{toolName}': {ex.Message}"
                };
            }
        }
    }
}