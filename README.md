# Alma e Arte

Repositório com o front-end Angular, a API ASP.NET Core e os projetos de testes.

## Estrutura

```text
frontend/       Aplicação Angular
backend/src/    API e camadas de domínio, aplicação e infraestrutura
backend/tests/  Testes de domínio, integração da API e E2E
docs/           Documentação do projeto
```

## Pré-requisitos

- .NET SDK 10.0.
- Node.js 22.22.3 ou superior (ou uma versão compatível com Angular 22) e npm.

## Executar o front-end

Em um terminal:

```powershell
cd frontend
npm install
npm start
```

O Angular ficará disponível em `http://localhost:4200`.

## Executar a API

Em outro terminal:

```powershell
cd backend
dotnet restore
dotnet run --project src/Api/GestaoDeCompras.WebApi/GestaoDeCompras.WebApi.csproj --launch-profile http
```

A API ficará disponível em `http://localhost:5278`. Ela oferece consulta das obras (`GET /api/obras`), registro de compra simulada (`POST /api/compras`) e confirmação simulada (`POST /api/compras/{id}/confirmar-pagamento`). As compras ficam em memória enquanto a API estiver em execução e são apagadas quando ela reinicia.

## Executar os testes

### Front-end

Na pasta `frontend`, execute:

```powershell
npm test
```

### Back-end: domínio e integração

Na pasta `backend`, execute os projetos de teste:

```powershell
dotnet test tests/GestaoDeCompras.Dominio.Tests/GestaoDeCompras.Dominio.Tests.csproj
dotnet test tests/GestaoDeCompras.Integracao.Tests/GestaoDeCompras.Integracao.Tests.csproj
```

Os testes de integração inicializam a API com `WebApplicationFactory`; não é necessário iniciar a API separadamente para eles.

### Back-end: E2E

O teste E2E automatiza o navegador e precisa que a API e o Angular estejam rodando nos endereços acima. Na primeira execução, gere o projeto e instale o Chromium do Playwright. Na pasta `backend`, execute:

```powershell
dotnet build tests/GestaoDeCompras.E2E.Tests/GestaoDeCompras.E2E.Tests.csproj
powershell -ExecutionPolicy Bypass -File tests/GestaoDeCompras.E2E.Tests/bin/Debug/net10.0/playwright.ps1 install chromium
dotnet test tests/GestaoDeCompras.E2E.Tests/GestaoDeCompras.E2E.Tests.csproj
```
