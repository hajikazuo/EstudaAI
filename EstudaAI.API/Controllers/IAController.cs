using EstudaAI.API.Services.Interfaces;
using EstudaAI.Common.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EstudaAI.API.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class IAController : ControllerBase
    {
        private readonly IOllamaService _ollamaService;

        public IAController(IOllamaService ollamaService)
        {
            _ollamaService = ollamaService;
        }

        [HttpPost]
        public async Task<IActionResult> GetPerguntas([FromBody] OllamaRequestDto dto, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(dto.Vestibular) || string.IsNullOrWhiteSpace(dto.Tema))
            {
                return BadRequest("Vestibular e Tema são obrigatórios.");
            }

            var result = await _ollamaService.Perguntas(dto, cancellationToken);
            return Ok(result);
        }
    }
}
