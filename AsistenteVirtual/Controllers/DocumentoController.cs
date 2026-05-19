using AsistenteVirtual.Models;
using AsistenteVirtual.Services;
using DocumentFormat.OpenXml.Packaging;
using System.IO;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace AsistenteVirtual.Controllers
{
    public class DocumentoController : Controller
    {
        private readonly IGeminiService _iaService;

        // Constructor
        public DocumentoController()
        {
            _iaService =
                new OpenAIService();
        }

        // GET: Documento
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> Analizar(
            DocumentoViewModel model)
        {
            // Validar archivo
            if (model.Archivo == null)
            {
                ViewBag.Error =
                    "Debe seleccionar un archivo.";

                return View("Index", model);
            }

            // Validar extensión
            var extension =
                Path.GetExtension(
                    model.Archivo.FileName);

            if (extension.ToLower() != ".docx")
            {
                ViewBag.Error =
                    "Solo se permiten archivos .docx";

                return View("Index", model);
            }

            // Leer documento
            string textoDocumento =
                await LeerDocumento(
                    model.Archivo);

            // Validar contenido
            if (string.IsNullOrWhiteSpace(
                textoDocumento))
            {
                ViewBag.Error =
                    "No se pudo leer contenido del documento.";

                return View("Index", model);
            }

            // Enviar a OpenAI
            model.ResultadoAnalisis =
                await _iaService
                    .AnalizarDocumento(
                        textoDocumento);

            // Mostrar resultado
            return View("Index", model);
        }

        private async Task<string> LeerDocumento(
            HttpPostedFileBase archivo)
        {
            using (var memoryStream =
                new MemoryStream())
            {
                // Copiar stream
                await archivo.InputStream
                    .CopyToAsync(memoryStream);

                // Reiniciar posición
                memoryStream.Position = 0;

                // Abrir Word
                using (WordprocessingDocument wordDoc =
                    WordprocessingDocument.Open(
                        memoryStream,
                        false))
                {
                    // Obtener body
                    var body =
                        wordDoc.MainDocumentPart
                               .Document
                               .Body;

                    // Retornar texto
                    return body.InnerText;
                }
            }
        }
    }
}