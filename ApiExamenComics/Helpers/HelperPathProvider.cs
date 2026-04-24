using ApiExamenComics.Models;
using Microsoft.AspNetCore.Http;

namespace ApiExamenComics.Helpers
{
    public class HelperPathProvider
    {
        private IWebHostEnvironment hostEnvironment;
        private IHttpContextAccessor httpContextAccessor;
        public HelperPathProvider(IWebHostEnvironment hostEnvironment, IHttpContextAccessor httpContextAccessor)
        {
            this.hostEnvironment = hostEnvironment;
            this.httpContextAccessor = httpContextAccessor;
        }

        public async Task<List<FileResponse>> ObtenerImagenesComoBase64Async()
        {
            var listaArchivos = new List<FileResponse>();

            string rutaDirectorio = Path.Combine(hostEnvironment.WebRootPath, "images");

            if (!Directory.Exists(rutaDirectorio))
            {
                return listaArchivos;
            }

            string[] rutasArchivos = Directory.GetFiles(rutaDirectorio);
            var request = httpContextAccessor.HttpContext?.Request;
            foreach (string ruta in rutasArchivos)
            {
                string nombreArchivo = Path.GetFileName(ruta);
                string urlCompleta = $"{request.Scheme}://{request.Host}/images/{nombreArchivo}";

                listaArchivos.Add(new FileResponse
                {
                    fileName = nombreArchivo,
                    urlPath = urlCompleta
                });
            }

            return listaArchivos;
        }

        public async Task<string> GuardarImagenAsync(string nombreArchivo, string contenidoBase64)
        {
            string rutaDirectorio = Path.Combine(hostEnvironment.WebRootPath, "images");

            

            if (contenidoBase64.Contains(","))
            {
                contenidoBase64 = contenidoBase64.Substring(contenidoBase64.IndexOf(",") + 1);
            }

            string rutaFisicaCompleta = Path.Combine(rutaDirectorio, nombreArchivo);

            byte[] bytesArchivo = Convert.FromBase64String(contenidoBase64);

            await File.WriteAllBytesAsync(rutaFisicaCompleta, bytesArchivo);

            return $"/images/{nombreArchivo}";
        }
    }
}
