using System;
using System.Text.Json;
using System.Threading.Tasks;
using AragonStudioAI.AI.Contracts;
using AragonStudioAI.Domain.ValueObjects;
using AragonStudioAI.Context;
using AragonStudioAI.AI.ToolCalling;
using System.Diagnostics;

namespace AragonStudioAI.AI.Services
{
    public class ChatService
    {
        private readonly IAIProvider _provider;
        private readonly ConversationContext _conversationContext;
        private readonly ToolExecutor _toolExecutor;
        private readonly ToolContext _toolContext;

        public ChatService(
            IAIProvider provider,
            ConversationContext conversationContext,
            ToolExecutor toolExecutor,
            ToolContext toolContext)
        {
            _provider = provider;
            _conversationContext = conversationContext;
            _toolExecutor = toolExecutor;
            _toolContext = toolContext;

            Debug.WriteLine($"🏗️ ChatService creado. HashCode: {this.GetHashCode()}");
            Debug.WriteLine($"   ToolContext.Revit HashCode: {_toolContext.Revit.GetHashCode()}");
        }

        public async Task<string> SendUserMessageAsync(string userMessage)
        {
            Debug.WriteLine($"=== ChatService.SendUserMessageAsync ===");
            Debug.WriteLine($"📊 ChatService Hash: {this.GetHashCode()}");
            Debug.WriteLine($"📊 ToolContext.Revit Hash: {_toolContext.Revit.GetHashCode()}");
            Debug.WriteLine($"Mensaje: {userMessage}");

            _conversationContext.Messages.Add(new ChatMessage
            {
                Role = "user",
                Content = userMessage
            });

            // ============================================
            // COMANDO DE PRUEBA: "test vista"
            // ============================================
            if (userMessage.Trim().ToLower() == "test vista")
            {
                Debug.WriteLine("🔧 Ejecutando comando 'test vista'");

                if (_toolContext.Revit.Document == null)
                {
                    Debug.WriteLine($"❌ ToolContext.Revit.Document es NULL");
                    Debug.WriteLine($"   RevitContext Hash: {_toolContext.Revit.GetHashCode()}");
                    return "❌ Error: El contexto de Revit no tiene un documento abierto.\n" +
                           "Asegúrate de abrir un proyecto y hacer clic en el botón de Aragón Studio AI.";
                }

                Debug.WriteLine($"✅ Documento: {_toolContext.Revit.Document.Title}");
                Debug.WriteLine($"✅ RevitContext Hash: {_toolContext.Revit.GetHashCode()}");

                var result = await _toolExecutor.ExecuteToolAsync("GetActiveView", _toolContext);

                if (result.Success)
                {
                    Debug.WriteLine($"✅ Resultado: {result.Message}");
                    _conversationContext.Messages.Add(new ChatMessage
                    {
                        Role = "assistant",
                        Content = result.Message
                    });
                    return result.Message;
                }
                else
                {
                    Debug.WriteLine($"❌ Error: {result.Error}");
                    _conversationContext.Messages.Add(new ChatMessage
                    {
                        Role = "assistant",
                        Content = $"❌ Error: {result.Error}"
                    });
                    return $"❌ Error: {result.Error}";
                }
            }

            // ============================================
            // COMANDO DE PRUEBA: "test proyecto"
            // ============================================
            if (userMessage.Trim().ToLower() == "test proyecto")
            {
                Debug.WriteLine("🔧 Ejecutando comando 'test proyecto'");

                if (_toolContext.Revit.Document == null)
                {
                    return "❌ Error: No hay un documento abierto en Revit.";
                }

                var result = await _toolExecutor.ExecuteToolAsync("GetProjectInfo", _toolContext);

                if (result.Success)
                {
                    Debug.WriteLine($"✅ Resultado: {result.Message}");
                    _conversationContext.Messages.Add(new ChatMessage
                    {
                        Role = "assistant",
                        Content = result.Message
                    });
                    return result.Message;
                }
                else
                {
                    Debug.WriteLine($"❌ Error: {result.Error}");
                    _conversationContext.Messages.Add(new ChatMessage
                    {
                        Role = "assistant",
                        Content = $"❌ Error: {result.Error}"
                    });
                    return $"❌ Error: {result.Error}";
                }
            }

            // ============================================
            // CHAT NORMAL CON IA (DeepSeek)
            // ============================================
            Debug.WriteLine("📤 Enviando a DeepSeek");
            string reply = await ProcessWithAI(userMessage);

            _conversationContext.Messages.Add(new ChatMessage
            {
                Role = "assistant",
                Content = reply
            });

            return reply;
        }

        // ============================================
        // PROCESAR CON DETECCIÓN DE INTENCIÓN + IA
        // ============================================
        private async Task<string> ProcessWithAI(string userMessage)
        {
            try
            {
                string intentPrompt = $@"Eres un asistente que analiza preguntas sobre Revit. 
Responde SOLO con un JSON con este formato exacto:

- Si la pregunta es sobre el PROYECTO (nombre, ubicación, archivo, modelo, lo que tengo abierto):
{{""tool"":""GetProjectInfo"",""parameters"":null}}

- Si la pregunta es sobre la VISTA ACTIVA (vista, en qué vista, que vista, que estoy viendo, vista actual, planta, sección, 3D):
{{""tool"":""GetActiveView"",""parameters"":null}}

- Si la pregunta es sobre TODAS LAS VISTAS (vistas del proyecto, que vistas tengo, listar vistas):
{{""tool"":""GetAllViews"",""parameters"":null}}

- Si la pregunta es sobre ELEMENTOS SELECCIONADOS (selección, seleccionado, que tengo seleccionado, elementos seleccionados):
{{""tool"":""GetSelectedElements"",""parameters"":null}}

- Si la pregunta es sobre CANTIDAD DE ELEMENTOS (cuántos, cantidad, número de muros, puertas, ventanas, tuberías, pilares, columnas, etc.):
{{""tool"":""GetElementCount"",""parameters"":""Categoría""}}

- Si la pregunta es un SALUDO, CHISTE o CONVERSACIÓN NORMAL:
{{""tool"":""Chat"",""parameters"":null}}

Pregunta del usuario: ""{userMessage}""

RESPONDE SOLO EL JSON, NADA MÁS.";

                var intentMessages = new System.Collections.Generic.List<Domain.ValueObjects.ChatMessage>
                {
                    new Domain.ValueObjects.ChatMessage { Role = "system", Content = intentPrompt }
                };

                string intentResponse = await _provider.SendMessageAsync(intentMessages);

                using var doc = JsonDocument.Parse(intentResponse);
                var root = doc.RootElement;
                string tool = root.GetProperty("tool").GetString() ?? "Chat";
                string parameters = root.TryGetProperty("parameters", out var paramElement)
                    ? paramElement.GetString()
                    : null;

                if (tool == "GetElementCount" && string.IsNullOrEmpty(parameters))
                {
                    parameters = "Elementos";
                }

                if (tool != "Chat")
                {
                    var result = await _toolExecutor.ExecuteToolAsync(tool, _toolContext, parameters);

                    if (result.Success && result.Data != null)
                    {
                        return FormatearResultado(tool, result);
                    }
                    else
                    {
                        return $"❌ No pude obtener esa información: {result.Message}";
                    }
                }

                return await EnviarChatNormal(userMessage);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"❌ Error en ProcessWithAI: {ex.Message}");
                return await EnviarChatNormal(userMessage);
            }
        }

        // ============================================
        // FORMATEAR RESULTADO DE HERRAMIENTAS
        // ============================================
        private string FormatearResultado(string tool, ToolResult result)
        {
            var data = result.Data;
            if (data == null) return result.Message;

            var dataType = data.GetType();

            switch (tool)
            {
                case "GetProjectInfo":
                    var projectName = dataType.GetProperty("Name")?.GetValue(data);
                    var projectPath = dataType.GetProperty("Path")?.GetValue(data);
                    var views = dataType.GetProperty("NumberOfViews")?.GetValue(data);
                    return $"📂 **Proyecto:** {projectName}\n📍 **Ubicación:** {projectPath}\n📄 **Vistas:** {views}";

                case "GetActiveView":
                    var viewName = dataType.GetProperty("Name")?.GetValue(data);
                    var viewType = dataType.GetProperty("ViewType")?.GetValue(data);
                    return $"👁️ **Vista activa:** {viewName}\n📋 **Tipo:** {viewType}";

                case "GetAllViews":
                    var viewCount = dataType.GetProperty("Count")?.GetValue(data);
                    var viewList = dataType.GetProperty("Views")?.GetValue(data) as System.Collections.IList;
                    if (viewList != null && viewList.Count > 0)
                    {
                        string viewNames = "";
                        foreach (var v in viewList)
                        {
                            var vType = v.GetType();
                            var vName = vType.GetProperty("Name")?.GetValue(v);
                            var vTypeName = vType.GetProperty("ViewType")?.GetValue(v);
                            viewNames += $"\n• {vName} (Tipo: {vTypeName})";
                        }
                        return $"📄 **Tienes {viewCount} vistas en el proyecto:**{viewNames}";
                    }
                    return $"📄 {result.Message}";

                case "GetSelectedElements":
                    var count = dataType.GetProperty("Count")?.GetValue(data);
                    var elements = dataType.GetProperty("Elements")?.GetValue(data) as System.Collections.IList;
                    if (elements != null && elements.Count > 0)
                    {
                        string details = "\n\n**Detalles:**";
                        foreach (var elem in elements)
                        {
                            var elemType = elem.GetType();
                            var id = elemType.GetProperty("Id")?.GetValue(elem);
                            var elemName = elemType.GetProperty("Name")?.GetValue(elem);
                            var categoryName = elemType.GetProperty("Category")?.GetValue(elem);
                            details += $"\n• {categoryName}: {elemName} (ID: {id})";
                        }
                        return $"📌 **{result.Message}**{details}";
                    }
                    return $"📌 {result.Message}";

                case "GetElementCount":
                    var elementCategory = dataType.GetProperty("Category")?.GetValue(data);
                    var totalCount = dataType.GetProperty("Count")?.GetValue(data);
                    if (!string.IsNullOrEmpty(elementCategory?.ToString()))
                    {
                        if (elementCategory.ToString() == "Elementos")
                        {
                            return $"📊 El proyecto tiene **{totalCount}** elementos en total.";
                        }
                        return $"📊 Hay **{totalCount}** elementos de categoría **'{elementCategory}'**.";
                    }
                    return $"📊 {result.Message}";

                default:
                    return result.Message;
            }
        }

        // ============================================
        // ENVIAR CHAT NORMAL A DEEPSEEK
        // ============================================
        private async Task<string> EnviarChatNormal(string userMessage)
        {
            try
            {
                var projectResult = await _toolExecutor.ExecuteToolAsync("GetProjectInfo", _toolContext);
                string contextInfo = "";
                if (projectResult.Success && projectResult.Data != null)
                {
                    var dataType = projectResult.Data.GetType();
                    var projectName = dataType.GetProperty("Name")?.GetValue(projectResult.Data);
                    if (projectName != null)
                    {
                        contextInfo = $"\n\nContexto: El usuario está trabajando en el proyecto '{projectName}' en Revit.";
                    }
                }

                if (!string.IsNullOrEmpty(contextInfo))
                {
                    var lastMessage = _conversationContext.Messages[^1];
                    _conversationContext.Messages[_conversationContext.Messages.Count - 1] = new ChatMessage
                    {
                        Role = lastMessage.Role,
                        Content = lastMessage.Content + contextInfo
                    };
                }

                return await _provider.SendMessageAsync(_conversationContext.Messages);
            }
            catch (Exception ex)
            {
                return $"❌ Error al comunicarme con DeepSeek: {ex.Message}";
            }
        }
    }
}