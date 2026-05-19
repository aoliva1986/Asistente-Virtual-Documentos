using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Configuration;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace AsistenteVirtual.Services
{
    public class OpenAIService : IGeminiService
    {
        private readonly HttpClient _httpClient;

        public OpenAIService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<string> AnalizarDocumento(
            string texto)
        {
            try
            {
                // Validar documento vacío
                if (string.IsNullOrWhiteSpace(texto))
                {
                    return
                        "El documento no contiene texto.";
                }

                // Limitar tamaño
                if (texto.Length > 4000)
                {
                    texto =
                        texto.Substring(0, 4000);
                }

                // API KEY
                var apiKey =
                    ConfigurationManager
                    .AppSettings["OpenAIApiKey"];

                if (string.IsNullOrWhiteSpace(apiKey))
                {
                    return
                        "No se encontró OpenAIApiKey en Web.config";
                }

                // URL OpenAI
                var url =
                    "https://api.openai.com/v1/chat/completions";

                // Header Authorization
                _httpClient.DefaultRequestHeaders.Clear();

                _httpClient.DefaultRequestHeaders.Add(
                    "Authorization",
                    $"Bearer {apiKey}");

                // Prompt IA
                string prompt = $@"
                        Eres un analista documental experto.

                        Analiza el siguiente documento y genera:

                        1. Resumen ejecutivo
                        2. Temas principales
                        3. Riesgos detectados
                        4. Recomendaciones
                        5. Conclusión final

                        Documento:
                        {texto}
                        ";

                // Body request
                var body = new
                {
                    model = "gpt-4o-mini",

                    messages = new[]
                    {
                        new
                        {
                            role = "system",
                            content =
                                "Eres un experto analista documental."
                        },

                        new
                        {
                            role = "user",
                            content = prompt
                        }
                    },

                    temperature = 0.7
                };

                // Serializar JSON
                var json =
                    JsonConvert.SerializeObject(body);

                // Content HTTP
                var content =
                    new StringContent(
                        json,
                        Encoding.UTF8,
                        "application/json");

                // Request
                var response =
                    await _httpClient.PostAsync(
                        url,
                        content);

                // Leer respuesta
                var responseJson =
                    await response.Content
                        .ReadAsStringAsync();

                // Validar errores HTTP
                if (!response.IsSuccessStatusCode)
                {
                    return
                        "Error OpenAI: "
                        + response.StatusCode
                        + "\n\n"
                        + responseJson;
                }

                // Parsear JSON
                JObject data =
                    JObject.Parse(responseJson);

                // Obtener respuesta IA
                return data["choices"][0]
                           ["message"]
                           ["content"]
                           .ToString();
            }
            catch (Exception ex)
            {
                return
                    "Error procesando documento: "
                    + ex.Message;
            }
        }
    }
}