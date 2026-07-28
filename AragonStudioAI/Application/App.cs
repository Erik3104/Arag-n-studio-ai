using Autodesk.Revit.UI;
using System;
using System.Reflection;
using AragonStudioAI.Resources.Icons;
using AragonStudioAI.UI.Main;

namespace AragonStudioAI.Application
{
    public class App : IExternalApplication
    {
        public static readonly DockablePaneId PaneId =
            new DockablePaneId(
                new Guid("a1b2c3d4-e5f6-7890-abcd-ef1234567891"));

        public Result OnStartup(UIControlledApplication app)
        {
            AppHost.Initialize();

            string tabName = "Aragón Studio AI";
            string assemblyPath = Assembly.GetExecutingAssembly().Location;

            try
            {
                app.CreateRibbonTab(tabName);
            }
            catch { }

            RibbonPanel panel = app.CreateRibbonPanel(tabName, "Asistente IA");

            PushButtonData buttonData = NewBtn(
                "AragonStudioAI",
                "Chat IA",
                typeof(Command).FullName,
                "AragonStudioAI.svg",
                assemblyPath
            );

            PushButton button = panel.AddItem(buttonData) as PushButton;
            button.ToolTip = "Abrir el asistente de IA para Revit";

            var window = AppHost.Resolve<MainWindow>();
            if (window != null)
            {
                app.RegisterDockablePane(PaneId, "Aragón Studio AI", window);
            }

            return Result.Succeeded;
        }

        public Result OnShutdown(UIControlledApplication app)
        {
            AppHost.Shutdown();
            return Result.Succeeded;
        }

        private PushButtonData NewBtn(string name, string text, string className, string iconFile, string assemblyPath)
        {
            return new PushButtonData(name, text, assemblyPath, className)
            {
                LargeImage = SvgLoader.LoadSvg($"Resources/Icons/{iconFile}", 32),
                Image = SvgLoader.LoadSvg($"Resources/Icons/{iconFile}", 16)
            };
        }
    }
}