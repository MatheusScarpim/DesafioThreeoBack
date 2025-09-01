using DesafioThreeo.Models;
using DesafioThreeo.Service;
using Microsoft.AspNetCore.Mvc;

namespace DesafioThreeo.Controllers
{
    [ApiController]
    [Route("query")]
    public class QueryController : ControllerBase
    {
        private readonly IQueryService _queryService;

        public QueryController(IQueryService queryService)
        {
            _queryService = queryService;
        }

        [HttpPost]
        public async Task<IActionResult> Query([FromBody] QueryRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Question))
                return BadRequest("Pergunta não pode ser vazia.");

            try
            {
                var response = await _queryService.QueryAsync(request.Question);

                return Content(response, "application/json");   
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno: {ex.Message}");
            }
        }
    }
}
