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
                Format = "json",
                Think = false,
                KeepAlive = "30m",
                Options = new RequestOptions
                {
                    Temperature = 0.2f,
                    NumCtx = 4096,
                    NumPredict = 2048
                }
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

        private static string BuildPrompt(OllamaRequestDto dto)
        {
            return $$"""
        Você é um especialista em questões de vestibular.

        Vestibular: {{dto.Vestibular}}
        Tema: {{dto.Tema}}

        Gere 4 questões de múltipla escolha:
        - 3 questões inéditas.
        - 1 questão real do vestibular informado.
        - 5 alternativas por questão.
        - Apenas uma alternativa correta.
        - Nível de dificuldade compatível com o vestibular.

        Responda exclusivamente em JSON:

        {
          "perguntas": [
            {
              "enunciado": "",
              "alternativas": ["", "", "", "", ""],
              "respostaCorreta": 0
            }
          ]
        }

        respostaCorreta representa o índice da alternativa correta (0 a 4).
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
