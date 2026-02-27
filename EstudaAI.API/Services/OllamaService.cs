using EstudaAI.API.Configurations;
using EstudaAI.API.Services.Interfaces;
using EstudaAI.Common.DTOs;
using Microsoft.Extensions.Options;
using OllamaSharp;
using OllamaSharp.Models;
using System.Text;
using System.Text.Json;

namespace EstudaAI.API.Services
{
    public class OllamaService : IOllamaService
    {
        private readonly IOllamaApiClient _ollamaClient;
        private readonly string _model;

        public OllamaService(IOllamaApiClient ollamaClient, IOptions<OllamaSettings> options)
        {
            _ollamaClient = ollamaClient;
            _model = options.Value.ModelVersion;
        }

        public async Task<OllamaResponseDto> Perguntas(OllamaRequestDto dto, CancellationToken cancellationToken = default)
        {
            var prompt = BuildPrompt(dto);

            var request = new GenerateRequest
            {
                Model = _model,
                Prompt = prompt,
                Stream = false,
                Format = "json"
            };

            var sb = new StringBuilder();

            await foreach (var chunk in _ollamaClient.GenerateAsync(request, cancellationToken).WithCancellation(cancellationToken))
            {
                if (!string.IsNullOrWhiteSpace(chunk?.Response))
                {
                    sb.Append(chunk.Response);
                }
            }

            var fullResponse = sb.ToString().Trim();
            var jsonResponse = ExtractJson(fullResponse);

            if (string.IsNullOrWhiteSpace(jsonResponse))
                throw new InvalidOperationException("Resposta vazia do Ollama");

            var result = JsonSerializer.Deserialize<OllamaResponseDto>(jsonResponse,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            if (result is null)
                throw new InvalidOperationException("Resposta inválida do modelo");

            return result;
        }

        private string BuildPrompt(OllamaRequestDto dto)
        {
            var vestibular = dto.Vestibular;
            var tema = dto.Tema;

            return $$"""
Você é uma plataforma de estudos para vestibular.

Vestibular: "{{vestibular}}"
Tema de estudo: "{{tema}}"

Tarefa:
- Gere 2 perguntas de múltipla escolha sobre o tema informado.
- Gere 1 pergunta real que já caiu no vestibular "{{vestibular}}", relacionada ao tema.
- As perguntas devem ter 5 alternativas.
- Apenas UMA alternativa correta.
- Informe corretamente qual alternativa é a correta.
- Seja rigoroso com o conteúdo (nível vestibular).

Formato de resposta:
Retorne EXCLUSIVAMENTE um JSON válido no seguinte formato:

{
  "perguntas": [
    {
      "enunciado": "texto da pergunta",
      "alternativas": [
        "alternativa A",
        "alternativa B",
        "alternativa C",
        "alternativa D",
        "alternativa E"
      ],
      "respostaCorreta": 0
    }
  ]
}

NÃO escreva explicações fora do JSON.
NÃO use markdown.
""";
        }

        private static string? ExtractJson(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return null;

            var first = text.IndexOf('{');
            var last = text.LastIndexOf('}');
            if (first >= 0 && last > first)
                return text.Substring(first, last - first + 1);

            return null;
        }
    }
}
