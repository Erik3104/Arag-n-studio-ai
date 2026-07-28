using System.Threading.Tasks;
using AragonStudioAI.AI.ToolCalling;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System.Diagnostics;

namespace AragonStudioAI.Tools.Observe
{
    public class GetActiveViewTool : ITool
    {
        public string Name => "GetActiveView";
        public string Description => "Obtiene la vista activa en Revit";
        public bool RequiresApproval => false;

        public async Task<ToolResult> ExecuteAsync(ToolContext context, object? parameters = null)
        {
            Debug.WriteLine("=== GetActiveViewTool EJECUTADA ===");
            await Task.Delay(10);

            // Verificar RevitContext
            if (context.Revit == null)
            {
                Debug.WriteLine("❌ context.Revit es NULL");
                return new ToolResult
                {
                    Success = false,
                    Error = "RevitContext es NULL"
                };
            }

            Debug.WriteLine($"✅ RevitContext existe");

            var uiDoc = context.Revit.UiDocument;
            var doc = context.Revit.Document;

            if (uiDoc == null)
            {
                Debug.WriteLine("❌ UiDocument es NULL");
                return new ToolResult
                {
                    Success = false,
                    Error = "No hay ningún proyecto abierto en Revit (UiDocument NULL)."
                };
            }

            Debug.WriteLine($"✅ UiDocument existe");

            if (doc == null)
            {
                Debug.WriteLine("❌ Document es NULL");
                return new ToolResult
                {
                    Success = false,
                    Error = "Document es NULL"
                };
            }

            Debug.WriteLine($"✅ Document existe: {doc.Title}");

            try
            {
                var view = uiDoc.ActiveView;
                if (view == null)
                {
                    Debug.WriteLine("❌ ActiveView es NULL");
                    return new ToolResult
                    {
                        Success = false,
                        Error = "No hay una vista activa."
                    };
                }

                Debug.WriteLine($"✅ Vista activa: {view.Name}");
                Debug.WriteLine($"   Tipo: {view.ViewType}");

                return new ToolResult
                {
                    Success = true,
                    Message = $"Vista activa: {view.Name}",
                    Data = new
                    {
                        Name = view.Name,
                        ViewType = view.ViewType.ToString(),
                        IsTemplate = view.IsTemplate
                    }
                };
            }
            catch (System.Exception ex)
            {
                Debug.WriteLine($"❌ Excepción: {ex.Message}");
                return new ToolResult
                {
                    Success = false,
                    Error = $"Error al obtener la vista: {ex.Message}"
                };
            }
        }
    }
}