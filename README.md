<!-- Informações pertinentes sobre o projeto -->

# API de Usuarios com C# + MySQL + Docker Compose

Projeto de exemplo com API em ASP.NET Core (Minimal API) e banco MySQL, orquestrados com Docker Compose.

## Visao geral

- API: C# (.NET 8)
- Banco: MySQL 8
- Orquestracao: Docker Compose
- Seed inicial de dados: `app/init.sql`

A API expoe endpoints para listar usuarios e buscar usuario por ID.

## Estrutura do projeto

```text
.
|-- docker-compose.yml
|-- docker_compose.sln
|-- README.md
`-- app/
    |-- Dockerfile
    |-- Program.cs
    |-- UsuariosApi.csproj
    `-- init.sql
```

## Pre-requisitos

- Docker Desktop instalado e iniciado
- Docker Compose (ja incluido no Docker Desktop)

Para validar se o Docker esta ativo:

```powershell
docker version
```

## Como executar

Na raiz do projeto:

```powershell
docker compose up --build
```

Servicos esperados:

- API em `http://localhost:8000`
- MySQL exposto na porta `3307`

Para parar:

```powershell
docker compose down
```

Para parar e remover volumes:

```powershell
docker compose down -v
```

## Endpoints

### 1) Health check da API

- Metodo: `GET`
- URL: `http://localhost:8000/`

Resposta esperada:

```json
{
  "status": "ok",
  "mensagem": "API rodando com MySQL"
}
```

### 2) Listar usuarios

- Metodo: `GET`
- URL: `http://localhost:8000/usuarios`

### 3) Buscar usuario por ID

- Metodo: `GET`
- URL: `http://localhost:8000/usuarios/1`

## Testes rapidos (PowerShell)

```powershell
Invoke-RestMethod -Uri "http://localhost:8000/" | ConvertTo-Json -Depth 6
Invoke-RestMethod -Uri "http://localhost:8000/usuarios" | ConvertTo-Json -Depth 6
Invoke-RestMethod -Uri "http://localhost:8000/usuarios/1" | ConvertTo-Json -Depth 6
```

## Dados iniciais

O arquivo `app/init.sql` cria a tabela `usuarios` e popula 5 registros iniciais com:

- `nome`
- `email`
- `telefone`

## Configuracao de conexao

A API usa as variaveis abaixo (com defaults):

- `DB_HOST` (default: `db`)
- `DB_USER` (default: `root`)
- `DB_PASSWORD` (default: `root`)
- `DB_NAME` (default: `usuarios_db`)

## Solucao de problemas

### Erro 503 no endpoint `/usuarios`

No inicio do `docker compose up --build`, o MySQL pode ainda estar inicializando.
Nesse periodo, a API responde `503 Banco de dados indisponivel`.

Aguarde alguns segundos e teste novamente:

```powershell
Invoke-RestMethod -Uri "http://localhost:8000/usuarios" | ConvertTo-Json -Depth 6
```

### Docker nao sobe

- Confirme que o Docker Desktop esta aberto.
- Verifique com `docker version` se ha resposta do server.

## Desenvolvimento local (sem Docker)

Opcionalmente, para rodar so a API localmente:

```powershell
dotnet run --project .\app\UsuariosApi.csproj
```

Observacao: para os endpoints de banco funcionarem, o MySQL precisa estar acessivel com os dados de conexao esperados.
