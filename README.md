# OrderAccumulator

Sistema que registra ordens de compra/venda de ativos (PETR4, VALE3, VIIA4) e acumula a exposição financeira de cada ativo em tempo real, rejeitando ordens que ultrapassem o limite de exposição permitido.

## Tecnologias

**Backend** (`backend/`) — C# em Clean Architecture (Domain, Application, Infrastructure, Api)

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET_11-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Entity Framework Core](https://img.shields.io/badge/EF_Core-512BD4?style=for-the-badge&logo=nuget&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
![FluentValidation](https://img.shields.io/badge/FluentValidation-0078D4?style=for-the-badge&logo=dotnet&logoColor=white)
![Swagger](https://img.shields.io/badge/Swagger-85EA2D?style=for-the-badge&logo=swagger&logoColor=black)
![xUnit](https://img.shields.io/badge/xUnit-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)

**Frontend** (`front/`)

![React](https://img.shields.io/badge/React_19-61DAFB?style=for-the-badge&logo=react&logoColor=black)
![TypeScript](https://img.shields.io/badge/TypeScript-3178C6?style=for-the-badge&logo=typescript&logoColor=white)
![Vite](https://img.shields.io/badge/Vite-646CFF?style=for-the-badge&logo=vite&logoColor=white)
![MUI](https://img.shields.io/badge/MUI-007FFF?style=for-the-badge&logo=mui&logoColor=white)
![TanStack Query](https://img.shields.io/badge/TanStack_Query-FF4154?style=for-the-badge&logo=reactquery&logoColor=white)
![Axios](https://img.shields.io/badge/Axios-5A29E4?style=for-the-badge&logo=axios&logoColor=white)
![React Hook Form](https://img.shields.io/badge/React_Hook_Form-EC5990?style=for-the-badge&logo=reacthookform&logoColor=white)
![Zod](https://img.shields.io/badge/Zod-3E67B1?style=for-the-badge&logo=zod&logoColor=white)

**Infraestrutura**

![Docker](https://img.shields.io/badge/Docker-2496ED?style=for-the-badge&logo=docker&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL_Server_2022-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)

## Estrutura do repositório

```
desafio/
├── backend/            # API .NET (OrderAccumulator)
│   ├── src/
│   │   ├── OrderAccumulator.Domain
│   │   ├── OrderAccumulator.Application
│   │   ├── OrderAccumulator.Infrastructure
│   │   └── OrderAccumulator.Api
│   ├── tests/
│   └── docker-compose.yml
└── front/              # SPA React (formulário de registro de ordens)
    └── src/
```

## Pré-requisitos

- [.NET SDK 11](https://dotnet.microsoft.com/download) ou superior
- [Node.js](https://nodejs.org/) 20+ e npm
- [Docker](https://www.docker.com/products/docker-desktop/) (para o banco de dados)
- [dotnet-ef](https://learn.microsoft.com/ef/core/cli/dotnet) (ferramenta de migrations):
  ```bash
  dotnet tool install --global dotnet-ef
  ```

## Como instalar e rodar

### 1. Banco de dados

Na pasta `backend/`, suba o container do SQL Server:

```bash
cd backend
docker compose up -d
```

Isso sobe um SQL Server 2022 em `localhost:1434` (usuário `sa`, senha definida em `docker-compose.yml`), já configurado na connection string de `appsettings.Development.json`.

### 2. Backend (API)

Ainda na pasta `backend/`, aplique as migrations do banco e suba a API:

```bash
dotnet ef database update --project src/OrderAccumulator.Infrastructure --startup-project src/OrderAccumulator.Api
dotnet run --project src/OrderAccumulator.Api
```

A API sobe em `http://localhost:5207` (HTTP) / `https://localhost:7156` (HTTPS, com Swagger em `/swagger`).

> No VS Code, com a extensão **C# Dev Kit** instalada, você também pode abrir `OrderAccumulator.slnx` e rodar com **F5**.

### 3. Frontend

Em outro terminal, na pasta `front/`:

```bash
cd front
npm install
npm run dev
```

A aplicação sobe em `http://localhost:5173` e por padrão já consome a API em `http://localhost:5207` (fallback definido em `src/lib/apiClient.ts`). Se quiser apontar para outra URL, crie um arquivo `front/.env` (ignorado pelo Git) com:

```
VITE_API_BASE_URL=http://localhost:5207
```

### 4. Rodando os testes do backend

Na pasta `backend/`:

```bash
dotnet test
```

## Regras de negócio

- Cada ordem tem um ativo (`PETR4`, `VALE3` ou `VIIA4`), um lado (`C` compra / `V` venda), quantidade (1 a 99.999) e preço (maior que zero, até 999,99, com no máximo 2 casas decimais).
- A cada ordem aceita, o valor (`quantidade × preço`, positivo para compra e negativo para venda) é somado à exposição acumulada daquele ativo.
- Se a nova exposição (em módulo) ultrapassar o limite de **R$ 1.000.000,00**, a ordem é rejeitada e a exposição permanece inalterada.
- A resposta da API sempre retorna a exposição atual do ativo, mesmo quando a ordem é rejeitada.

---

> This is a challenge by [Coodesh](https://coodesh.com/)
