using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace AragonStudioAI.Revit.Context
{
    public class RevitContext
    {
        public UIDocument UiDocument { get; set; }
        public Document Document { get; set; }
        public UIApplication UiApplication { get; set; }
        public bool HasActiveDocument => Document != null && UiDocument != null;
    }
}