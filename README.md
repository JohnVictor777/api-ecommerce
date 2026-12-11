# API E-commerce: ASP.NET Core 10, PostgreSQL e Arquitetura Modular

<img width="1983" height="793" alt="capa" src="https://github.com/user-attachments/assets/9e98ee56-70d9-4142-b28a-838bdb7c3f4a" />

## Visão Geral

Este projeto é uma **API RESTful** de e-commerce construída com **ASP.NET Core 10** e **C#**, utilizando **Entity Framework Core** com **PostgreSQL**. O projeto aplica **Vertical Slicing (organização por Features)**, autenticação stateless com **JWT**, hash de senhas com **BCrypt**, validação automática com **FluentValidation**, logging estruturado com **Serilog**, **Rate Limiting**, **Health Checks** ativos de banco de dados e containerização com **Docker**.

---

## Funcionalidades Implementadas

- **Autenticação e Autorização JWT:** Login com geração de token (`sub`, `email`, `role`), proteção por perfis (`User`, `Admin`), isolamento de recursos por usuário (evitando IDOR) e **Rate Limiting** nas rotas de autenticação.
- **Gerenciamento de Usuários:** Cadastro público (`POST /api/Usuario`), consulta paginada (`Admin`), edição e exclusão restritas ao próprio usuário ou `Admin`, com e-mail normalizado em minúsculas, unicidade garantida e senha com hash BCrypt.
- **Gerenciamento de Produtos:** Catálogo público paginado (`GET /api/Produto`), criação, atualização e remoção restritas a `Admin`, incluindo controle e visibilidade de **estoque**.
- **Carrinho de Compras:** Um carrinho ativo por usuário autenticado (ID obtido do JWT), validação de estoque na adição/atualização e cálculo dinâmico de totais.
- **Gerenciamento de Pedidos e Checkout:** Criação direta (`POST /api/Pedido`) ou conversão do carrinho em pedido (`POST /api/Pedido/checkout`), vínculo com o usuário, **baixa automática de estoque** e restauração de estoque em cancelamentos (`POST /api/Pedido/{id}/cancelar` ou atualização por `Admin`).
- **Processamento de Pagamentos:** Criação vinculada ao pedido do usuário com valor obtido diretamente de `pedido.Total`, prevenção de duplicidade e sincronização automática do status do pedido (`Aprovado` → `Processando`; `Recusado`/`Estornado` → `Cancelado` com devolução de estoque).
- **Observabilidade e Operação:**
  - `GET /health` verificando conectividade real com o PostgreSQL (`DatabaseHealthCheck`).
  - Logging estruturado com **Serilog** via configuração (`appsettings.json` / `appsettings.Production.json`).
  - Middlewares globais de logging de requisições (`RequestLoggingMiddleware`) e tratamento centralizado de erros (`ErrorHandlingMiddleware`).

---

## Arquitetura e Design

O projeto combina **Vertical Slicing** (agrupamento por domínio em `Features/`) com camadas internas bem definidas (`Controllers`, `Services`, `Repositories`, `Models`, `DTOs`, `Validators`):

```txt
api-ecommerce/
├── .github/workflows/ci.yml             # CI com build, testes e verificação da imagem Docker
├── docs/                                # Diagramas de arquitetura e walkthroughs
├── Dockerfile                           # Build multi-stage com usuário não-root ($APP_UID)
├── docker-compose.yml                   # Ambiente local (API na 5050:8080 + PostgreSQL 17 na 5433:5432)
├── docker-compose.prod.yml              # Stack de produção (API vinculada a 127.0.0.1 para proxy TLS)
├── .env.example                         # Modelo único de variáveis (dotnet run e Docker)
└── src/
    ├── ApiEcommerce/
    │   ├── Data/                        # ConnectionFactory (DbContext), DesignTimeFactory e AdminSeeder
    │   ├── Extensions/                  # DependencyInjectionConfig
    │   ├── Features/
    │   │   ├── Api.Auth/
    │   │   ├── Api.Carrinhos/
    │   │   ├── Api.Pagamentos/
    │   │   ├── Api.Pedidos/
    │   │   ├── Api.Produtos/
    │   │   └── Api.Usuarios/
    │   ├── Migrations/                  # Migrations EF Core (PostgreSQL)
    │   ├── Shared/                      # Exceptions, Filters, HealthChecks, Middlewares, Models, Services
    │   ├── appsettings.json
    │   ├── appsettings.Production.json
    │   └── Program.cs
    └── ApiEcommerce.Tests/              # Testes unitários (xUnit + Moq) e integração

```

---

## Tecnologias Utilizadas

* **Backend:** ASP.NET Core 10, C#
* **Banco de Dados:** PostgreSQL 17 + Entity Framework Core (`Npgsql.EntityFrameworkCore.PostgreSQL`)
* **Validação:** FluentValidation + `FluentValidationFilter`
* **Segurança:** JWT Bearer, BCrypt.Net-Next, ASP.NET Core Rate Limiter, CORS configurável
* **Documentação:** Swagger / OpenAPI (em `Development`)
* **Logs e Saúde:** Serilog (`Console`, `File`), `Microsoft.Extensions.Diagnostics.HealthChecks`
* **Testes:** xUnit, Moq, Microsoft.AspNetCore.Mvc.Testing / EF Core InMemory
* **Container & CI:** Docker, Docker Compose, GitHub Actions

---

## Como Executar Localmente

### 1. Com Docker (Recomendado)

**Pré-requisitos:** Docker e Docker Compose V2 (`docker compose`).

1. Clone o repositório e crie o `.env` na raiz a partir do exemplo:
   ```bash
   git clone https://github.com/JohnVictor777/api-ecommerce.git
   cd api-ecommerce
   cp .env.example .env
   ```

2. Edite o `.env` definindo `POSTGRES_PASSWORD`, `Jwt__Key` (mínimo 32 bytes), `Admin__Email`, `Admin__Password` e `API_PORT=5050` (se necessário).
3. Suba os containers:
```bash
docker compose up -d --build

```


4. Acesse:
* API: `http://localhost:5050`
* Swagger: `http://localhost:5050/swagger`
* Healthcheck: `http://localhost:5050/health`



> **Nota sobre portas e rede local:** O `docker-compose.yml` expõe o PostgreSQL na porta `5433:5432` e a API na porta `5050:8080` no host para evitar conflito quando as portas `5432` ou `5000` já estão ocupadas por outros serviços/containers. Na rede interna `ecommerce-network`, o banco continua acessível em `Host=db;Port=5432`. O container da API aguarda o `healthcheck` do PostgreSQL e aplica migrations pendentes automaticamente quando `Database__AutoMigrateOnStartup=true`.

### 2. Sem Docker (Direto no Host)

**Pré-requisitos:** .NET 10 SDK e PostgreSQL 17 em execução.

1. Crie o arquivo `.env` em `src/ApiEcommerce/.env` (usando a mesma convenção do `.env.example`, ajustando `ConnectionStrings__DefaultConnection` para `Host=localhost;...`):
```bash
cp .env.example src/ApiEcommerce/.env

```


2. Execute a API:
```bash
cd src/ApiEcommerce
dotnet run

```


3. Acesse `http://localhost:5088/swagger`.

### Executar Testes

```bash
dotnet test src/ApiEcommerce/ApiEcommerce.sln

```

---

## Segurança e Perfis de Acesso

1. Cadastre um usuário via `POST /api/Usuario` (`nome`, `email`, `senha`).
2. Autentique via `POST /api/Auth/login` para obter o token JWT.
3. Envie no header: `Authorization: Bearer SEU_TOKEN`.

| Perfil | Origem | Permissões |
| --- | --- | --- |
| `User` | Cadastro via API | Gerenciar apenas o próprio cadastro, próprio carrinho, próprios pedidos (criação, checkout, consulta e cancelamento enquanto `Pendente`) e pagamentos dos próprios pedidos. |
| `Admin` | Seed inicial (`Admin__Email` / `Admin__Password`) | Acesso administrativo completo: listar usuários, CRUD de produtos/estoque, atualizar status de pedidos e aprovar/recusar/estornar pagamentos. |

> A listagem e consulta de produtos (`GET /api/Produto` e `GET /api/Produto/{id}`) são públicas.

---

## Deploy em Produção (PaaS: Render / Railway / Fly.io)

O projeto está preparado para deploy em PaaS usando o [Dockerfile](https://www.google.com/search?q=Dockerfile) + PostgreSQL gerenciado:

* O container respeita automaticamente a variável `PORT` injetada pela plataforma (fallback `8080`).
* A conexão com o banco aceita tanto `ConnectionStrings__DefaultConnection` quanto `DATABASE_URL` no formato `postgres://...` / `postgresql://...` (convertida automaticamente via `DatabaseConnectionStringHelper`).
* **Render:** use o blueprint [render.yaml](https://www.google.com/search?q=render.yaml) (*New + → Blueprint*) para provisionar automaticamente a API Docker e o banco PostgreSQL gerenciado.
* **Railway:** conecte o repositório usando o [railway.toml](https://www.google.com/search?q=railway.toml), adicione o plugin PostgreSQL e referencie `${{Postgres.DATABASE_URL}}` em `DATABASE_URL`.

### Variáveis Obrigatórias em Produção

* `ASPNETCORE_ENVIRONMENT=Production`
* `DATABASE_URL` **ou** `ConnectionStrings__DefaultConnection` (string PostgreSQL)
* `Jwt__Key` (segredo forte com >= 32 bytes — ex.: `openssl rand -base64 32`)
* `Jwt__Issuer` e `Jwt__Audience`
* `Cors__AllowedOrigins` (origens permitidas separadas por vírgula, ex.: `https://loja.seudominio.com`)
* `Admin__Email` e `Admin__Password` (opcional para bootstrap inicial)
* `Database__AutoMigrateOnStartup` (`true` para instância única; defina `false` se executar migrations via job/pipeline dedicado antes do rollout)

### Boas Práticas Aplicadas para Produção

* **Reverse Proxy com TLS:** Em PaaS, o TLS é terminado pelo load balancer da plataforma. Em VPS própria, o [docker-compose.prod.yml](https://www.google.com/search?q=docker-compose.prod.yml) vincula a API em `127.0.0.1:8080:8080` para que ela nunca fique exposta em HTTP puro na internet (coloque Nginx, Caddy ou Traefik com HTTPS na frente).
* **Healthcheck Real:** `/health` testa a conexão ativa com o PostgreSQL (`200 Healthy` / `503 Unhealthy`).
* **Swagger desabilitado em Produção:** habilitado somente quando `ASPNETCORE_ENVIRONMENT=Development`.

---

## Front-end (Angular + Vercel)

* **Isolamento:** Desenvolvido em branch dedicada (`feat/frontend-angular`) ou repositório próprio para manter deploy e ciclo de release independentes da API.
* **Consumo da API:** Configurado com `environment.ts` (`http://localhost:5050`) e `environment.prod.ts` (`https://api-ecommerce-bhkb.onrender.com`), interceptor JWT (`Authorization: Bearer <token>`) e tratamento de respostas `401`/`403`.
* **CORS:** Após publicar na Vercel, incluir a URL do front-end em `Cors__AllowedOrigins` no ambiente de produção da API.

---

## Roadmap

* [x] Autenticação e Autorização JWT + Controle de acesso por dono/perfil
* [x] Validação com FluentValidation
* [x] Migração para PostgreSQL + Docker / Compose
* [x] Controle de estoque, checkout a partir do carrinho e integração pedido-pagamento
* [x] HealthCheck ativo de banco, CORS e Rate Limiting
* [x] CI com GitHub Actions (build, testes e build Docker)
* [ ] Cache distribuído com Redis
* [ ] Mensageria assíncrona (RabbitMQ / Kafka)
* [ ] CD automatizado para ambiente de produção

---

## Desenvolvido por

**John Victor do E. Santo**

```

<FollowUp label="Quer iniciar o projeto Angular na branch feat/frontend-angular agora?" query="Como criar a branch feat/frontend-angular e estruturar os serviços e o interceptor JWT em Angular para consumir a API em [https://api-ecommerce-bhkb.onrender.com](https://api-ecommerce-bhkb.onrender.com)?"/>

```
