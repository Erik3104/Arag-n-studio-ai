using AragonStudioAI.AI.ToolCalling;
using Autodesk.Revit.DB;
using System.Linq;
using System.Threading.Tasks;

namespace AragonStudioAI.Tools.Observe
{
    public class GetElementCountTool : ITool
    {
        public string Name => "GetElementCount";
        public string Description => "Obtiene el número de elementos de un tipo específico en el proyecto";
        public bool RequiresApproval => false;

        public async Task<ToolResult> ExecuteAsync(ToolContext context, object? parameters = null)
        {
            await Task.Delay(10);

            var doc = context.Revit.Document;
            if (doc == null)
            {
                return new ToolResult
                {
                    Success = false,
                    Error = "No hay ningún proyecto abierto en Revit."
                };
            }

            string categoryName = parameters as string ?? "";

            if (string.IsNullOrEmpty(categoryName))
            {
                var collector = new FilteredElementCollector(doc);
                var allElements = collector.WhereElementIsNotElementType().ToList();
                int count = allElements.Count;

                return new ToolResult
                {
                    Success = true,
                    Message = $"El proyecto tiene {count} elementos en total.",
                    Data = new { TotalElements = count }
                };
            }

            var categoryCollector = new FilteredElementCollector(doc);
            var categoryElements = categoryCollector
                .WhereElementIsNotElementType()
                .Where(e => e.Category != null && e.Category.Name == categoryName)
                .ToList();

            int categoryCount = categoryElements.Count;

            return new ToolResult
            {
                Success = true,
                Message = $"Hay {categoryCount} elementos de categoría '{categoryName}'.",
                Data = new { Category = categoryName, Count = categoryCount }
            };
        }
    }
}