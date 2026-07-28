using System.Linq;
using System.Threading.Tasks;
using AragonStudioAI.AI.ToolCalling;
using Autodesk.Revit.DB;
using System.Diagnostics;

namespace AragonStudioAI.Tools.Observe
{
    public class GetProjectInfoTool : ITool
    {
        public string Name => "GetProjectInfo";
        public string Description => "Obtiene información del proyecto BIM abierto en Revit";
        public bool RequiresApproval => false;

        public async Task<ToolResult> ExecuteAsync(ToolContext context, object? parameters = null)
        {
            Debug.WriteLine("=== GetProjectInfoTool EJECUTADA ===");
            await Task.Delay(10);

            if (context.Revit == null)
            {
                Debug.WriteLine("❌ context.Revit es NULL");
                return new ToolResult
                {
                    Success = false,
                    Error = "RevitContext es NULL"
                };
            }

            var doc = context.Revit.Document;
            if (doc == null)
            {
                Debug.WriteLine("❌ Document es NULL");
                return new ToolResult
                {
                    Success = false,
                    Error = "No hay ningún proyecto abierto en Revit (Document NULL)."
                };
            }

            Debug.WriteLine($"✅ Document existe: {doc.Title}");

            try
            {
                var viewCollector = new FilteredElementCollector(doc);
                var views = viewCollector.OfClass(typeof(View)).ToList();
                int viewCount = views.Count;

                Debug.WriteLine($"✅ Vistas en el proyecto: {viewCount}");

                return new ToolResult
                {
                    Success = true,
                    Message = $"Proyecto: {doc.Title}",
                    Data = new
                    {
                        Name = doc.Title,
                        Path = doc.PathName,
                        IsModified = doc.IsModified,
                        NumberOfViews = viewCount
                    }
                };
            }
            catch (System.Exception ex)
            {
                Debug.WriteLine($"❌ Excepción: {ex.Message}");
                return new ToolResult
                {
                    Success = false,
                    Error = $"Error al obtener información del proyecto: {ex.Message}"
                };
            }
        }
    }
}