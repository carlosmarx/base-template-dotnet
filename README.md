# BaseTemplate — .NET 10 API Template

Template de API empresarial em .NET 10 com Clean Architecture, pronto para produção. Inclui autenticação JWT, autorização baseada em permissões, auditoria automática, observabilidade, cache, upload de arquivos e suíte de testes completa.

## Índice

- [Stack](#stack)
- [Arquitetura](#arquitetura)
- [Início Rápido](#início-rápido)
- [Configuração](#configuração)
- [Endpoints da API](#endpoints-da-api)
- [Autenticação e Autorização](#autenticação-e-autorização)
- [Testes](#testes)
- [Observabilidade](#observabilidade)
- [Usar como Base de um Novo Projeto](#usar-como-base-de-um-novo-projeto)

---

## Stack

| Camada | Tecnologia |
|---|---|
| Runtime | .NET 10 / ASP.NET Core |
| ORM | Entity Framework Core + PostgreSQL (Npgsql) |
| Autenticação | `Microsoft.AspNetCore.Authentication.JwtBearer` |
| Hash de senha | BCrypt.Net-Next (work factor ≥ 12) |
| Validação | FluentValidation |
| Mapeamento | Mapster |
| Cache | `IMemoryCache` + StackExchange.Redis |
| Logging | Serilog (JSON em produção) |
| Observabilidade | OpenTelemetry (traces + metrics, OTLP) |
| Testes | xUnit + FluentAssertions + NSubstitute + Testcontainers |
| Documentação | `Microsoft.AspNetCore.OpenApi` + Scalar UI |

---

## Arquitetura

Clean Architecture com dependências fluindo somente para dentro:

```
BaseTemplate.sln
├── src/
│   ├── Api/             — Controllers, Middlewares, Filtros, DI, Program.cs
│   ├── Application/     — Use cases, DTOs, Validadores, Interfaces (portas)
│   ├── Domain/          — Entidades, Value Objects, Eventos, abstrações
│   └── Infrastructure/  — EF Core, Repositórios, Redis, JWT, Storage, Serilog/OTel
└── tests/
    ├── UnitTests/        — Domain + Application (xUnit, NSubstitute)
    └── IntegrationTests/ — Repositórios + API (Testcontainers Postgres/Redis)
```

**Padrões principais:**

- **Result Pattern** — sem exceções no fluxo de negócio; handlers retornam `Result<T>` com `Error(Code, Message)`
- **Envelope de resposta** — todas as respostas seguem `{ success, message, data }` ou `{ success, message, errors[] }`
- **Permissões** — policy `HasPermission("recurso.ação")` em cada endpoint; roles concedem conjuntos de permissões
- **Refresh token rotation** — cada `/auth/refresh` revoga o token anterior; reutilização de token revogado revoga toda a cadeia
- **Audit interceptor** — `SaveChangesInterceptor` captura CREATE/UPDATE/DELETE automaticamente em `AuditLog`
- **CorrelationId** — middleware lê `X-Correlation-Id` ou gera novo GUID; propagado em logs, traces e respostas

---

## Início Rápido

### Pré-requisitos

- [Docker](https://docs.docker.com/get-docker/) e Docker Compose
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (somente para desenvolvimento local)

### Subir com Docker Compose

```bash
# 1. Clone o repositório
git clone <url-do-repo>
cd base-template

# 2. Crie o arquivo de variáveis de ambiente
cp docker/.env.example docker/.env
# Edite docker/.env e troque CHANGE_ME nos campos obrigatórios

# 3. Suba os containers
docker compose -f docker/docker-compose.yml up -d

# 4. Verifique
curl http://localhost:8080/health
```

A API estará em `http://localhost:8080`. A documentação interativa (Scalar UI) estará disponível em `http://localhost:8080/scalar` (somente em `Development`).

### Rodar localmente (sem Docker)

```bash
# Requer PostgreSQL e Redis em execução localmente

# Configure a connection string e JWT secret em src/Api/appsettings.Development.json
dotnet run --project src/Api
```

### Aplicar migrations

```bash
dotnet ef database update \
  --project src/Infrastructure \
  --startup-project src/Api
```

O seed inicial cria automaticamente:
- Todas as permissões do sistema
- Role `Administrator` (acesso total)
- Usuário admin: `admin@template.local` / `Admin@123456!`

---

## Configuração

Todas as variáveis de ambiente mapeiam para as chaves de configuração do ASP.NET Core com `__` como separador de seção.

| Variável / Chave | Descrição | Obrigatório |
|---|---|---|
| `ConnectionStrings__Default` | Connection string do PostgreSQL | Sim |
| `ConnectionStrings__Redis` | Host:porta do Redis (vazio = cache em memória) | Não |
| `Jwt__Secret` | Segredo JWT (mínimo 32 caracteres) | Sim |
| `Jwt__Issuer` | Issuer do token | Sim |
| `Jwt__Audience` | Audience do token | Sim |
| `Jwt__AccessTokenExpirationMinutes` | Validade do access token (padrão: 15) | Não |
| `Jwt__RefreshTokenExpirationDays` | Validade do refresh token (padrão: 7) | Não |
| `Security__BruteForceMaxAttempts` | Tentativas antes do lockout (padrão: 5) | Não |
| `Security__BruteForceLockoutMinutes` | Duração do lockout em minutos (padrão: 15) | Não |
| `Storage__LocalPath` | Diretório para upload de arquivos | Não |
| `Observability__ServiceName` | Nome do serviço para OTel | Não |
| `Observability__OtlpEndpoint` | Endpoint OTLP para traces/metrics | Não |

Para o Docker Compose, copie `docker/.env.example` para `docker/.env` e preencha os valores.

---

## Endpoints da API

Base URL: `http://localhost:8080/api/v1`

### Autenticação — `/auth`

| Método | Rota | Descrição | Auth |
|---|---|---|---|
| `POST` | `/auth/login` | Login com e-mail e senha | — |
| `POST` | `/auth/refresh` | Renova o access token via refresh token | — |
| `POST` | `/auth/logout` | Revoga o refresh token atual | Bearer |
| `POST` | `/auth/revoke` | Revoga qualquer refresh token (admin) | Bearer |
| `GET` | `/auth/me` | Retorna dados do usuário autenticado | Bearer |

### Usuários — `/users`

| Método | Rota | Permissão |
|---|---|---|
| `GET` | `/users` | `users.read` |
| `GET` | `/users/{id}` | `users.read` |
| `POST` | `/users` | `users.create` |
| `PUT` | `/users/{id}` | `users.update` |
| `DELETE` | `/users/{id}` | `users.delete` |
| `PATCH` | `/users/{id}/status` | `users.update` |
| `POST` | `/users/{id}/reset-password` | `users.reset-password` |

### Perfis — `/roles`

| Método | Rota | Permissão |
|---|---|---|
| `GET` | `/roles` | `roles.read` |
| `GET` | `/roles/{id}` | `roles.read` |
| `POST` | `/roles` | `roles.create` |
| `PUT` | `/roles/{id}` | `roles.update` |
| `PUT` | `/roles/{id}/permissions` | `roles.update` |
| `PUT` | `/roles/{id}/users` | `roles.update` |
| `DELETE` | `/roles/{id}` | `roles.delete` |

### Permissões — `/permissions`

| Método | Rota | Permissão |
|---|---|---|
| `GET` | `/permissions` | `permissions.read` |
| `GET` | `/permissions/{id}` | `permissions.read` |
| `POST` | `/permissions` | `permissions.create` |
| `PUT` | `/permissions/{id}` | `permissions.update` |

### Arquivos — `/files`

| Método | Rota | Permissão |
|---|---|---|
| `POST` | `/files` | `files.create` |
| `GET` | `/files/{id}` | `files.read` |
| `DELETE` | `/files/{id}` | `files.delete` |

### Configurações — `/settings`

| Método | Rota | Permissão |
|---|---|---|
| `GET` | `/settings` | `settings.read` |
| `GET` | `/settings/{key}` | `settings.read` |
| `POST` | `/settings` | `settings.create` |
| `PUT` | `/settings/{key}` | `settings.update` |
| `DELETE` | `/settings/{key}` | `settings.delete` |

### Auditoria — `/audit`

| Método | Rota | Permissão |
|---|---|---|
| `GET` | `/audit` | `audit.read` |

### Health Checks

| Rota | Descrição |
|---|---|
| `GET /health` | Status geral (banco + Redis) |
| `GET /health/live` | Liveness (processo vivo) |
| `GET /health/ready` | Readiness (dependências disponíveis) |

---

## Autenticação e Autorização

### Fluxo de login

```bash
# 1. Login
curl -X POST http://localhost:8080/api/v1/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@template.local","password":"Admin@123456!"}'

# Resposta: { "data": { "accessToken": "...", "refreshToken": "..." } }

# 2. Chamar endpoint protegido
curl http://localhost:8080/api/v1/users \
  -H "Authorization: Bearer <accessToken>"

# 3. Renovar token
curl -X POST http://localhost:8080/api/v1/auth/refresh \
  -H "Content-Type: application/json" \
  -d '{"refreshToken":"..."}'
```

### Modelo de permissões

Permissões seguem o formato `{recurso}.{ação}` (ex: `users.create`, `roles.read`). A role `Administrator` possui todas as permissões. Para criar novas permissões e atribuí-las a roles, use os endpoints de `/permissions` e `/roles/{id}/permissions`.

### Segurança

- Senhas com BCrypt (work factor 12)
- Lockout após 5 tentativas inválidas consecutivas (configurável)
- Rate limiting global (sliding window)
- Refresh token rotation — reuso de token revogado invalida toda a cadeia
- Security headers em todas as respostas (`X-Content-Type-Options`, `X-Frame-Options`, `CSP`, `HSTS` em HTTPS)

---

## Testes

```bash
# Testes unitários
dotnet test tests/UnitTests

# Testes unitários com cobertura
dotnet test tests/UnitTests \
  --collect:"XPlat Code Coverage" \
  --results-directory ./coverage

# Testes de integração (requer Docker)
dotnet test tests/IntegrationTests

# Todos os testes
dotnet test
```

Cobertura atual: **≥ 82%** (gate de CI: 80%).

Os testes de integração sobem automaticamente PostgreSQL e Redis via Testcontainers — nenhuma configuração manual necessária.

---

## Observabilidade

### Logs

Serilog com saída estruturada. Em `Development`, formato legível no console. Em `Production`, JSON para integração com qualquer stack (Elastic, Loki, Datadog…).

Cada log inclui `CorrelationId` rastreável via header `X-Correlation-Id`.

### Traces e Métricas (OpenTelemetry)

Configure `Observability__OtlpEndpoint` para exportar para qualquer backend compatível com OTLP (Jaeger, Tempo, Honeycomb, Datadog…):

```json
"Observability": {
  "ServiceName": "meu-servico",
  "OtlpEndpoint": "http://otel-collector:4317"
}
```

Instrumentação incluída: ASP.NET Core, HttpClient, EF Core, Runtime.

---

## Usar como Base de um Novo Projeto

```bash
# 1. Clone ou faça fork
git clone <url-do-repo> meu-novo-servico
cd meu-novo-servico

# 2. Renomeie os namespaces (substitua BaseTemplate pelo nome do seu projeto)
find . -type f \( -name "*.cs" -o -name "*.csproj" -o -name "*.slnx" \) \
  | xargs sed -i 's/BaseTemplate/MeuProjeto/g'

# Renomeie os arquivos .csproj e a solution
# Atualize o nome do container/imagem em docker-compose.yml e Dockerfile

# 3. Configure o .env
cp docker/.env.example docker/.env

# 4. Suba
docker compose -f docker/docker-compose.yml up -d
```

### Pontos de extensão

| O que adicionar | Onde |
|---|---|
| Novo módulo (ex: `Produtos`) | Adicione entidade em `Domain/`, handler em `Application/`, controller em `Api/` |
| Novo provider de storage | Implemente `IFileStorage` em `Infrastructure/Storage/` |
| Novo backend de cache | Implemente `ICacheService` em `Infrastructure/Caching/` |
| Eventos de domínio | Adicione `IDomainEvent` em `Domain/Abstractions/` |
| Novo exportador OTel | Configure em `Api/Extensions/ObservabilityExtensions.cs` |
| Migração EF | `dotnet ef migrations add <Nome> --project src/Infrastructure --startup-project src/Api` |
