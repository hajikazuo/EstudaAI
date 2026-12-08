export interface OllamaRequestDto {
  vestibular: string
  tema: string
}

export interface OllamaQuestionDto {
  enunciado: string
  alternativas: string[]
  respostaCorreta: number
}

export interface OllamaResponseDto {
  perguntas: OllamaQuestionDto[]
}
