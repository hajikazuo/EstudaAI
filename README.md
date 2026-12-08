# EstudaAI

Aplicação de estudos para vestibulares que utiliza inteligência artificial para gerar questões de múltipla escolha personalizadas de acordo com o vestibular e o tema selecionado pelo usuário.

A aplicação utiliza modelos de linguagem executados localmente através do Ollama, sem depender de APIs externas de inteligência artificial.

## Funcionalidades

- Geração de questões utilizando inteligência artificial.
- Personalização por vestibular e tema.
- Questões de múltipla escolha com cinco alternativas.
- Geração de gabarito.
- Execução local do modelo de inteligência artificial.
- Interface web desenvolvida em React.
- API REST com documentação Swagger.

## Tecnologias utilizadas

### Backend

- C#
- .NET 10
- ASP.NET Core Web API
- OllamaSharp
- OpenAPI / Swagger

### Frontend

- React 19
- TypeScript
- Vite
- Fetch API
- ESLint

### Inteligência artificial

- Ollama
- Qwen 3.5 4B

## Pré-requisitos

Antes de executar o projeto, instale:

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Node.js](https://nodejs.org/) — preferencialmente uma versão LTS compatível com o projeto
- [Ollama](https://ollama.com/download)
- [Git](https://git-scm.com/downloads)

## Instalação e execução

### 1. Clonar o repositório

```bash
git clone https://github.com/hajikazuo/EstudaAI.git
cd EstudaAI
```

### 2. Instalar o Ollama

Baixe e instale o Ollama através do site oficial:

https://ollama.com/download

Após a instalação, verifique se o Ollama está disponível:

```bash
ollama --version
```

### 3. Baixar o modelo de inteligência artificial

Execute o seguinte comando:

```bash
ollama pull qwen3.5:4b
```

Verifique se o modelo foi instalado corretamente:

```bash
ollama list
```

Opcionalmente, teste o modelo:

```bash
ollama run qwen3.5:4b
```

Caso o serviço do Ollama não esteja em execução, inicie-o:

```bash
ollama serve
```

Por padrão, o Ollama utiliza o endereço:

```text
http://localhost:11434
```

### 4. Configurar o backend

As configurações do Ollama estão disponíveis no arquivo `EstudaAI.API/appsettings.json`.

```json
{
  "Ollama": {
    "BaseUrl": "http://localhost:11434",
    "ModelVersion": "qwen3.5:4b"
  }
}
```

Caso deseje utilizar outro modelo, altere a propriedade `ModelVersion` e certifique-se de que ele esteja instalado no Ollama.

### 5. Executar o backend

Na raiz do repositório, execute:

```bash
cd EstudaAI.API
dotnet restore
dotnet run --launch-profile http
```

A API estará disponível em:

```text
http://localhost:5088
```

### 6. Configurar o frontend

Abra um novo terminal na raiz do repositório:

```bash
cd estudaai.react
npm install
```

Opcionalmente, crie um arquivo `.env.local` com as seguintes configurações:

```env
VITE_API_BASE_URL=/api
API_PROXY_TARGET=http://localhost:5088
```

Os valores acima já são utilizados por padrão na configuração atual do projeto.

### 7. Executar o frontend

```bash
npm run dev
```

A aplicação estará disponível em:

```text
http://localhost:57034
```

Para o funcionamento completo da aplicação, o Ollama, o backend e o frontend devem estar em execução.

Exemplo de requisição:

```json
{
  "vestibular": "ENEM",
  "tema": "Matemática"
}
```

Exemplo de resposta:

```json
{
  "perguntas": [
    {
      "enunciado": "Qual é a raiz quadrada de 144?",
      "alternativas": [
        "10",
        "11",
        "12",
        "13",
        "14"
      ],
      "respostaCorreta": 2
    }
  ]
}
```

A propriedade `respostaCorreta` representa o índice da alternativa correta, começando em zero.

## Observações

- O desempenho da geração de questões depende do hardware disponível e do modelo selecionado.
- As questões geradas pela IA podem conter imprecisões e devem ser revisadas.
- O proxy do Vite é destinado ao ambiente de desenvolvimento. Em produção, será necessário configurar o encaminhamento das requisições ou a política de CORS da API.

## Autor

Desenvolvido por [Nilton Kazuo](https://github.com/hajikazuo).
