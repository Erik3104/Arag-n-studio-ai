using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AragonStudioAI.AI.Contracts;
using AragonStudioAI.Domain.ValueObjects;

namespace AragonStudioAI.AI.Providers.Mock
{
    public class MockProvider : IAIProvider
    {
        public string ProviderName => "Mock";
        public bool IsAvailable => true;

        public async Task<string> SendMessageAsync(List<ChatMessage> messages)
        {
            await Task.Delay(500);

            if (messages.Count == 0)
                return "Hola, soy Aragón AI. ¿En qué puedo ayudarte?";

            var lastMessage = messages[^1].Content.ToLower();

            if (lastMessage.Contains("hola") || lastMessage.Contains("buenos") || lastMessage.Contains("saludo"))
                return "👋 ¡Hola! Soy el asistente de pruebas de Aragón Studio AI. Estoy listo para ayudarte.";

            if (lastMessage.Contains("proyecto") || lastMessage.Contains("archivo") || lastMessage.Contains("abierto"))
                return "📂 Estás trabajando en un proyecto de Revit. (Modo de pruebas - sin conexión real a Revit)";

            if (lastMessage.Contains("quién eres") || lastMessage.Contains("quien eres"))
                return "🤖 Soy **Aragón AI**, tu asistente de Inteligencia Artificial integrado en Autodesk Revit 2026. Actualmente estoy en modo de pruebas.";

            if (lastMessage.Contains("ayuda") || lastMessage.Contains("help"))
                return "❓ Puedo ayudarte con consultas sobre BIM. Pregúntame sobre el proyecto, el modelo o cualquier duda.";

            return $"📝 He recibido tu mensaje. Esta es una respuesta de prueba. Para respuestas reales, configura una API key de DeepSeek.";
        }
    }
}