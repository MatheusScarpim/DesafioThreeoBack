using DesafioThreeo.Models;
using DesafioThreeo.Service;
using Microsoft.AspNetCore.Mvc;

namespace DesafioThreeo.Controllers
{
    [ApiController]
    [Route("blob")]
    public class BlobController : ControllerBase
    {
        private readonly IBlobService _blobService;
        private readonly IVectorizationService _vectorizationService;

        public BlobController(IBlobService blobService, IVectorizationService vectorizationService)
        {
            _blobService = blobService;
            _vectorizationService = vectorizationService;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload([FromForm] UploadFileRequest request)
        {
            if (request.File == null || request.File.Length == 0)
                return BadRequest("Nenhum arquivo foi enviado.");

            try
            {
                var blobName = await _blobService.UploadFileAsync(request.File);

                await _vectorizationService.NotifyAsync(blobName);

                return Ok(new
                {
                    BlobName = blobName,
                    Message = "Arquivo enviado e vetorização disparada com sucesso."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno: {ex.Message}");
            }
        }
    }
}
