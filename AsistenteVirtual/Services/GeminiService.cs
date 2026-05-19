using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace AsistenteVirtual.Services
{
    public class GeminiService : IGeminiService
    {
        private readonly HttpClient _httpClient;

        public GeminiService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<string> AnalizarDocumento(
            string texto)
        {
            try
            {
                // Validar texto vacío
                if (string.IsNullOrWhiteSpace(texto))
                {
                    return
                        "El documento no contiene texto.";
                }

                // Limitar tamaño para evitar exceso de tokens
                if (texto.Length > 4000)
                {
                    texto =
                        texto.Substring(0, 4000);
                }

                // Obtener API KEY desde Web.config
                var apiKey =
                    ConfigurationManager
                    .AppSettings["GeminiApiKey"];

                if (string.IsNullOrWhiteSpace(apiKey))
                {
                    return
                        "No se encontró la API KEY de Gemini en Web.config";
                }

                // URL Gemini
                var url =
                    $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.0-flash:generateContent?key={apiKey}";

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
                    contents = new[]
                    {
                        new
                        {
                            parts = new[]
                            {
                                new
                                {
                                    text = prompt
                                }
                            }
                        }
                    }
                };

                // Serializar JSON
                var json =
                    JsonConvert.SerializeObject(body);

                // Crear contenido HTTP
                var content =
                    new StringContent(
                        json,
                        Encoding.UTF8,
                        "application/json");
                
                await Task.Delay(4000);

                // Enviar request
                var response =
                    await _httpClient
                        .PostAsync(url, content);

                // ERROR 429
                if (response.StatusCode ==
                    (HttpStatusCode)429)
                {
                    return @"
                            Gemini alcanzó el límite del plan gratuito.

                            Espere unos minutos e intente nuevamente.

                            Posibles causas:
                            - demasiadas solicitudes
                            - documento muy grande
                            - cuota gratuita agotada
                            ";
                }

                // Otros errores HTTP
                if (!response.IsSuccessStatusCode)
                {
                    return
                        "Error HTTP Gemini: "
                        + response.StatusCode;
                }

                // Leer respuesta
                var responseJson =
                    await response.Content
                        .ReadAsStringAsync();

                // Parsear JSON
                JObject data =
                    JObject.Parse(responseJson);

                // Validar respuesta
                if (data["candidates"] == null)
                {
                    return
                        "Gemini no devolvió resultados.";
                }

                // Obtener texto IA
                return data["candidates"][0]
                           ["content"]
                           ["parts"][0]
                           ["text"]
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