using System;
using Microsoft.Extensions.DependencyInjection;

namespace AragonStudioAI.Application
{
    public static class AppHost
    {
        private static IServiceProvider? _serviceProvider;
        private static readonly object _lock = new object();
        private static bool _isInitialized = false;

        public static void Initialize()
        {
            if (_isInitialized) return;

            lock (_lock)
            {
                if (_isInitialized) return;

                _serviceProvider = DependencyInjection.ConfigureServices();
                _isInitialized = true;
            }
        }

        public static T? Resolve<T>() where T : class
        {
            return _serviceProvider?.GetService<T>();
        }

        public static void Shutdown()
        {
            _isInitialized = false;
            _serviceProvider = null;
        }
    }
}