using AragonStudioAI.AI.Contracts;
using AragonStudioAI.AI.Providers.DeepSeek;
using AragonStudioAI.AI.Services;
using AragonStudioAI.AI.ToolCalling;
using AragonStudioAI.Context;
using AragonStudioAI.Revit.Context;
using AragonStudioAI.Tools.Observe;
using AragonStudioAI.UI.Main;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace AragonStudioAI.Application
{
    public static class DependencyInjection
    {
        public static IServiceProvider ConfigureServices()
        {
            var services = new ServiceCollection();

            // Contextos (Singleton)
            services.AddSingleton<SessionContext>();
            services.AddSingleton<UserContext>();
            services.AddSingleton<ConversationContext>();
            services.AddSingleton<ProjectContext>();
            services.AddSingleton<RevitContext>();
            services.AddSingleton<ToolContext>();

            // AI Provider
            services.AddSingleton<IAIProvider, DeepSeekProvider>();

            // Tools
            services.AddSingleton<ToolRegistry>();
            services.AddSingleton<ToolExecutor>();
            services.AddSingleton<ITool, GetProjectInfoTool>();
            services.AddSingleton<ITool, GetActiveViewTool>();
            services.AddSingleton<ITool, GetAllViewsTool>();
            services.AddSingleton<ITool, GetSelectedElementsTool>();
            services.AddSingleton<ITool, GetElementCountTool>();

            // Services
            services.AddSingleton<ChatService>();

            // UI
            services.AddSingleton<MainWindow>();

            var serviceProvider = services.BuildServiceProvider();
            var registry = serviceProvider.GetService<ToolRegistry>();
            if (registry != null)
            {
                foreach (var tool in serviceProvider.GetServices<ITool>())
                {
                    registry.RegisterTool(tool);
                }
            }

            return serviceProvider;
        }
    }
}