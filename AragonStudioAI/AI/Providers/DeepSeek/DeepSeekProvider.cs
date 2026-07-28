using AragonStudioAI.AI.Contracts;
using AragonStudioAI.Configuration;
using AragonStudioAI.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace AragonStudioAI.AI.Providers.DeepSeek
{
    public class DeepSeekProvider : IAIProvider
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private const string ApiUrl = "https://api.deepseek.com/v1/chat/completions";

        public string ProviderName => "DeepSeek";
        public bool IsAvailable => !string.IsNullOrEmpty(_apiKey);

        public DeepSeekProvider()
        {
            _httpClient = new HttpClient();
            _apiKey = AppSettings.Load().DeepSeekApiKey;
        }

        public async Task<string> SendMessageAsync(List<ChatMessage> messages)
        {
            if (!IsAvailable)
                throw new InvalidOperationException("API Key de DeepSeek no configurada.");

            var requestBody = new
            {
                model = "deepseek-v4-flash",
                messages = messages,
                temperature = 0.7,
                max_tokens = 2000
            };

            var json = JsonSerializer.Serialize(requestBody, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            var content = new StringContent(json, Encoding.UTF8, "application/json");
            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");

            try
            {
                var response = await _httpClient.PostAsync(ApiUrl, content);
                response.EnsureSuccessStatusCode();

                var responseStream = await response.Content.ReadAsStreamAsync();

                using var reader = new StreamReader(responseStream);
                string rawResponse = await reader.ReadToEndAsync();

                using var document = JsonDocument.Parse(rawResponse);
                var root = document.RootElement;

                string result = null;

                // Opción 1: Formato estándar con choices
                if (root.TryGetProperty("choices", out var choicesElement) &&
                    choicesElement.ValueKind == JsonValueKind.Array &&
                    choicesElement.GetArrayLength() > 0)
                {
                    var firstChoice = choicesElement[0];
                    if (firstChoice.TryGetProperty("message", out var messageElement))
                    {
                        if (messageElement.TryGetProperty("content", out var contentElement))
                        {
                            result = contentElement.GetString();
                        }
                    }
                }

                // Opción 2: Si no hay choices, buscar content directamente
                if (string.IsNullOrEmpty(result) && root.TryGetProperty("content", out var directContent))
                {
                    result = directContent.GetString();
                }

                // Opción 3: Si hay reasoning_content
                if (string.IsNullOrEmpty(result) && root.TryGetProperty("reasoning_content", out var reasoningContent))
                {
                    result = reasoningContent.GetString();
                }

                // Opción 4: Búsqueda recursiva
                if (string.IsNullOrEmpty(result))
                {
                    result = FindContentRecursive(root);
                }

                return result ?? "No se pudo extraer la respuesta de DeepSeek.";
            }
            catch (HttpRequestException ex)
            {
                if (ex.Message.Contains("401"))
                    throw new Exception("Error de autenticación: La API Key de DeepSeek es inválida o ha expirado.");
                if (ex.Message.Contains("402"))
                    throw new Exception("Error de pago: La cuenta de DeepSeek no tiene saldo suficiente.");
                throw new Exception($"Error de conexión con DeepSeek: {ex.Message}");
            }
            catch (JsonException ex)
            {
                throw new Exception($"Error al interpretar la respuesta de DeepSeek: {ex.Message}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error inesperado en DeepSeek: {ex.Message}");
            }
        }

        private string FindContentRecursive(JsonElement element)
        {
            if (element.ValueKind == JsonValueKind.String)
                return element.GetString();

            if (element.ValueKind == JsonValueKind.Object)
            {
                foreach (var property in element.EnumerateObject())
                {
                    if (property.Name.Equals("content", StringComparison.OrdinalIgnoreCase) ||
                        property.Name.Equals("text", StringComparison.OrdinalIgnoreCase) ||
                        property.Name.Equals("message", StringComparison.OrdinalIgnoreCase))
                    {
                        if (property.Value.ValueKind == JsonValueKind.String)
                            return property.Value.GetString();
                    }

                    var nestedResult = FindContentRecursive(property.Value);
                    if (!string.IsNullOrEmpty(nestedResult))
                        return nestedResult;
                }
            }

            if (element.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in element.EnumerateArray())
                {
                    var nestedResult = FindContentRecursive(item);
                    if (!string.IsNullOrEmpty(nestedResult))
                        return nestedResult;
                }
            }

            return null;
        }
    }
}