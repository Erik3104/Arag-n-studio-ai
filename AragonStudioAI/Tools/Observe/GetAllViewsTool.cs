using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AragonStudioAI.AI.ToolCalling;
using Autodesk.Revit.DB;

namespace AragonStudioAI.Tools.Observe
{
    public class GetAllViewsTool : ITool
    {
        public string Name => "GetAllViews";
        public string Description => "Obtiene todas las vistas del proyecto en Revit";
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

            // Obtener todas las vistas (excluyendo plantillas y vistas internas)
            var viewCollector = new FilteredElementCollector(doc);
            var allViews = viewCollector
                .OfClass(typeof(View))
                .Cast<View>()
                .Where(v => !v.IsTemplate && v.ViewType != ViewType.Internal)
                .ToList();

            if (allViews.Count == 0)
            {
                return new ToolResult
                {
                    Success = true,
                    Message = "No hay vistas en el proyecto.",
                    Data = new { Count = 0, Views = new List<object>() }
                };
            }

            // Crear lista de vistas con su información
            var viewList = new List<object>();
            foreach (var view in allViews)
            {
                viewList.Add(new
                {
                    Name = view.Name,
                    ViewType = view.ViewType.ToString(),
                    IsTemplate = view.IsTemplate
                });
            }

            // Crear un mensaje legible con los nombres de las vistas
            string viewNames = string.Join(", ", allViews.Select(v => $"'{v.Name}'"));

            return new ToolResult
            {
                Success = true,
                Message = $"El proyecto tiene {allViews.Count} vistas: {viewNames}",
                Data = new
                {
                    Count = allViews.Count,
                    Views = viewList
                }
            };
        }
    }
}