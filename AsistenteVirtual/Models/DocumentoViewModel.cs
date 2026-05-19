using System.Web;

namespace AsistenteVirtual.Models
{
    public class DocumentoViewModel
    {
        public HttpPostedFileBase Archivo { get; set; }

        public string ResultadoAnalisis { get; set; }
    }
}