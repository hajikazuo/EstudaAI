import { apiRequest } from './api'
import type { OllamaRequestDto, OllamaResponseDto } from '../types/ollama'

export function getPerguntas(
  dto: OllamaRequestDto,
  signal?: AbortSignal,
): Promise<OllamaResponseDto> {
  return apiRequest<OllamaResponseDto>('/IA/GetPerguntas', {
    method: 'POST',
    body: JSON.stringify(dto),
    signal,
  })
}
