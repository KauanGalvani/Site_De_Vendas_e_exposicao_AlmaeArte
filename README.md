# Alma e Arte

Repositório com o front-end Angular, a API ASP.NET Core e os projetos de testes.

## Estrutura

```text
frontend/       Aplicação Angular
backend/src/    API e camadas de domínio, aplicação e infraestrutura
backend/tests/  Testes de domínio, integração da API e E2E
docs/           Documentação do projeto
```

## Executar o front-end

```powershell
cd frontend
npm install
npm start
```

## Executar a API

```powershell
cd backend
dotnet restore
dotnet run --project src/Api/GestaoDeCompras.WebApi/GestaoDeCompras.WebApi.csproj
```

A API oferece consulta das obras (`GET /api/obras`), registro de compra simulada (`POST /api/compras`) e confirmação simulada (`POST /api/compras/{id}/confirmar-pagamento`). As compras ficam em memória enquanto o processo da API estiver em execução; elas não são preservadas após reiniciar a aplicação.

## Executar os testes

```powershell
# Front-end (na pasta frontend)
npm test

# Back-end (na pasta backend)
dotnet test
```

O teste E2E do back-end precisa da aplicação Angular e da API em execução nos endereços configurados no teste.
