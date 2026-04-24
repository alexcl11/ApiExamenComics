using ApiExamenComics.Helpers;
using ApiExamenComics.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ApiExamenComics.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestingFilesController : ControllerBase
    {
        private HelperPathProvider helper;
        public TestingFilesController(HelperPathProvider helper) 
        { 
            this.helper = helper; 
        }

        [HttpGet]
        [Route("[action]")]
        public async Task<ActionResult<List<FileResponse>>> Images()
        {
            return await this.helper.ObtenerImagenesComoBase64Async();
        }
        [HttpPost]
        public async Task<ActionResult<string>> Post([FromBody] FileModel file)
        {
            string url = await this.helper.GuardarImagenAsync(file.fileName, file.fileContent);
            return Ok(new { url = url });
        }
    }
}
