using System.Threading.Tasks;

namespace AsistenteVirtual.Services
{
    public interface IGeminiService
    {
        Task<string> AnalizarDocumento(string texto);
    }
}