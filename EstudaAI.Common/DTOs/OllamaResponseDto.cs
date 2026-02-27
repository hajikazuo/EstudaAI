using System;
using System.Collections.Generic;
using System.Text;

namespace EstudaAI.Common.DTOs
{
    public class OllamaResponseDto
    {
        public List<OllamaQuestionDto> Perguntas { get; set; } = new();
    }

    public class OllamaQuestionDto
    {
        public string Enunciado { get; set; } = string.Empty;
        public List<string> Alternativas { get; set; } = new();
        public int RespostaCorreta { get; set; } 
    }
}
