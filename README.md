# 🚚 Zelo Frota API

> Microsserviço de gestão de frotas e viagens desenvolvido em .NET 8, projetado com foco em alta coesão, separação de responsabilidades (CQRS + Mediator) e comunicação de alto desempenho via gRPC.

---

## 🏛️ Visão Geral e Decisões de Arquitetura

O projeto foi modelado para resolver o problema de gestão operacional de frotas (motoristas, veículos, destinos e viagens) com foco em desempenho, escalabilidade e manutenibilidade.

### Principais Decisões Técnicas

1. **Clean Architecture & DDD (Domain-Driven Design)**
   - O domínio (`Domain`) é o coração da aplicação, isolado de frameworks e detalhes de persistência.
   - Regras de negócio encapsuladas em Entidades e Value Objects, garantindo consistência invariável antes da persistência.

2. **CQRS com MediatR (Command Query Responsibility Segregation)**
   - **Comandos (Commands/Handlers):** Fluxos de escrita com validação de regras de negócio, persistência via repositórios e publicação de eventos.
   - **Consultas (Queries):** Consultas otimizadas diretamente para DTOs leves, desacopladas do ciclo de vida das entidades de domínio para ganho de performance e menor consumo de memória.

3. **Comunicação entre Microsserviços com gRPC** `[Em desenvolvimento / feature/implements-gRPC ]`
   - Utilização de **gRPC** com contratos tipados (`.proto`) para comunicação síncrona de baixa latência com serviços externos (ex: integração com o ecossistema financeiro `ContasService`).
   - Uso de Interceptors e injeção via `Grpc.Net.ClientFactory`.

4. **Resiliência e Políticas de Falha (Polly)**
   - Proteção de fronteiras externas contra falhas transitórias com políticas de *Retry*, *Circuit Breaker* e *Timeout*.

5. **Observabilidade e Telemetria**
   - Logs estruturados com **Serilog** exportados para Grafana Loki.
   - Métricas e tracing distribuído instrumentados com **OpenTelemetry** (suporte a traces de requisições HTTP e gRPC).

---

## 🛠️ Stack Tecnológica

- **Linguagem / Runtime:** C# | .NET 8
- **Padrões:** Clean Architecture, DDD, CQRS, Mediator, Repository Pattern, Outbox/Event-driven
- **Bancos de Dados:**
  - SQL Server / Relacional (Entity Framework Core)
  - MongoDB (para leituras analíticas e dados semiestruturados)
- **Comunicação & Mensageria:**
  - gRPC / Protocol Buffers *(em branch feature/implements-gRPC)*
  - Apache Kafka (Confluent.Kafka)
- **Resiliência & Ferramentas:** Polly, Refit, FluentValidation
- **Observabilidade:** Serilog, OpenTelemetry, Grafana Loki
- **Testes:** xUnit, Moq, Testes de Integração (WebApplicationFactory)

---

## 📁 Estrutura da Solução

```text
src/
├── Domain/          # Entidades, Value Objects, Enums e Interfaces fundamentais
├── Application/     # Use Cases (Commands, Queries, Handlers, DTOs e Contratos)
├── Infra/           # Acesso a dados (EF, Mongo), gRPC Clients, Kafka, Migrations
└── Api/             # Controllers, Middlewares, Filtros e Injeção de Dependências

tests/
├── DomainTests/         # Testes de regras de negócio e Value Objects
├── ApplicationTests/    # Testes unitários dos Handlers e validações
└── IntegrationsTests/   # Testes de ponta a ponta nas rotas da API
```

---

## ⚙️ Infraestrutura e Execução Local

### Migrations (Entity Framework)

- **Criar migration:**
  ```bash
  cd src/Infra
  dotnet ef migrations add InicialMigration --project Infra.csproj --startup-project ../Api/Api.csproj
  ```

- **Desfazer última migration:**
  ```bash
  cd src/Infra
  dotnet ef migrations remove --project Infra.csproj --startup-project ../Api/Api.csproj
  ```

- **Aplicar migrations pendentes no banco:**
  ```bash
  cd src/Infra
  dotnet-ef database update --project Infra.csproj --startup-project ../Api/Api.csproj
  ```

### Carga Inicial de Dados (Seeds)

- **Popular base de dados:**
  ```bash
  cd src/Api
  dotnet run -- seed:create
  ```

- **Limpar dados populados:**
  ```bash
  cd src/Api
  dotnet run -- seed:remove
  ```

---

## 🧪 Como Rodar os Testes

Para executar toda a suíte de testes (Unitários e Integração):

```bash
dotnet test
```
