using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using AragonStudioAI.Context;
using AragonStudioAI.Revit.Context;
using System.IO;

namespace AragonStudioAI.Application
{
    [Transaction(TransactionMode.Manual)]
    public class Command : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            try
            {
                // Asegurar que el DI está inicializado
                AppHost.Initialize();

                // ============================================
                // 1. LLENAR RevitContext
                // ============================================
                var revitContext = AppHost.Resolve<RevitContext>();
                if (revitContext != null)
                {
                    revitContext.UiApplication = commandData.Application;
                    revitContext.UiDocument = commandData.Application.ActiveUIDocument;
                    revitContext.Document = commandData.Application.ActiveUIDocument?.Document;
                }

                // ============================================
                // 2. ACTUALIZAR ProjectContext
                // ============================================
                var projectContext = AppHost.Resolve<ProjectContext>();
                if (projectContext != null && revitContext?.Document != null)
                {
                    projectContext.ProjectName = revitContext.Document.Title;
                    projectContext.ProjectPath = revitContext.Document.PathName;
                    projectContext.DocumentId = Path.GetFileNameWithoutExtension(revitContext.Document.PathName);
                }

                // ============================================
                // 3. MOSTRAR EL PANEL ACOPLABLE
                // ============================================
                var pane = commandData.Application.GetDockablePane(App.PaneId);
                if (pane != null)
                {
                    pane.Show();
                }
            }
            catch (System.Exception ex)
            {
                TaskDialog.Show("Error", ex.Message);
            }

            return Result.Succeeded;
        }
    }
}