using EstudaAI.API.DTOs;

namespace EstudaAI.API.Services.Interfaces
{
    public interface IOllamaService
    {
        Task<OllamaResponseDto> Perguntas(OllamaRequestDto dto, CancellationToken cancellationToken = default);
    }
}
