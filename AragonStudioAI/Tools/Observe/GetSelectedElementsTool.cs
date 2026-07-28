using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AragonStudioAI.AI.ToolCalling;
using Autodesk.Revit.DB;

namespace AragonStudioAI.Tools.Observe
{
    public class GetSelectedElementsTool : ITool
    {
        public string Name => "GetSelectedElements";
        public string Description => "Obtiene los elementos seleccionados en Revit";
        public bool RequiresApproval => false;

        public async Task<ToolResult> ExecuteAsync(ToolContext context, object? parameters = null)
        {
            await Task.Delay(10);

            var uiDoc = context.Revit.UiDocument;
            if (uiDoc == null)
            {
                return new ToolResult
                {
                    Success = false,
                    Error = "No hay ningún proyecto abierto en Revit."
                };
            }

            var selection = uiDoc.Selection;
            if (selection == null || selection.GetElementIds().Count == 0)
            {
                return new ToolResult
                {
                    Success = true,
                    Message = "No hay elementos seleccionados.",
                    Data = new { Count = 0, Elements = new List<object>() }
                };
            }

            var elementIds = selection.GetElementIds();
            var elements = new List<object>();
            var doc = context.Revit.Document;

            foreach (var id in elementIds)
            {
                var elem = doc.GetElement(id);
                if (elem != null)
                {
                    elements.Add(new
                    {
                        Id = id.Value,  // CORREGIDO: IntegerValue → Value
                        Name = elem.Name,
                        Category = elem.Category?.Name ?? "Sin categoría"
                    });
                }
            }

            return new ToolResult
            {
                Success = true,
                Message = $"Hay {elements.Count} elementos seleccionados.",
                Data = new
                {
                    Count = elements.Count,
                    Elements = elements
                }
            };
        }
    }
}