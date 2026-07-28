using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace AragonStudioAI.AI.ToolCalling
{
    public class ToolRegistry
    {
        private readonly Dictionary<string, ITool> _tools = new();

        public void RegisterTool(ITool tool)
        {
            if (!_tools.ContainsKey(tool.Name))
            {
                _tools.Add(tool.Name, tool);
                Debug.WriteLine($"✅ Tool registrada: {tool.Name}");
            }
            else
            {
                Debug.WriteLine($"⚠️ Tool ya registrada: {tool.Name}");
            }
        }

        public ITool? GetTool(string name)
        {
            _tools.TryGetValue(name, out var tool);
            if (tool != null)
            {
                Debug.WriteLine($"✅ Tool encontrada: {name}");
            }
            else
            {
                Debug.WriteLine($"❌ Tool NO encontrada: {name}");
                Debug.WriteLine($"   Tools disponibles: {string.Join(", ", _tools.Keys)}");
            }
            return tool;
        }

        public List<ITool> GetAllTools()
        {
            return _tools.Values.ToList();
        }

        public List<string> GetAllToolNames()
        {
            return _tools.Keys.ToList();
        }
    }
}