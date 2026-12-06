# 05 — Arquitetura do back-end

## Projetos e responsabilidades

| Projeto | Responsabilidade | Referencia |
|---|---|---|
| `EscoSeller.Domain` | Entidades, value objects (`Money`), enums, regras puras (RN-*), exceções de domínio | — |
| `EscoSeller.Application` | Casos de uso (commands/queries), DTOs, validação (FluentValidation), **interfaces** de repositório e serviços externos | Domain |
| `EscoSeller.Infra.Data` | `DbContext`, mapeamentos, migrations, repositórios, unidade de trabalho/transações | Application, Domain |
| `EscoSeller.Infra.ExternalServices` | Supabase Storage, envio de e-mail (SMTP), futuros: WhatsApp API | Application |
| `EscoSeller.Infra.Artifacts` | PDF de pendências (PDFsharp-MigraDoc), BR Code Pix + QR Code, redimensionamento de imagens (SkiaSharp) | Application |
| `EscoSeller.WebApi` | Endpoints, autenticação JWT, autorização, CORS, ProblemDetails, DI, health check | Todos (composition root) |

Regra de ouro: **dependências apontam para dentro** (WebApi → Infra → Application → Domain).
Domain não conhece EF, HTTP nem Supabase.

### Testes
```
src/back-end/tests/
├── EscoSeller.Domain.Tests           regras RN-* (unitários, sem I/O) + teste de dependências da camada
├── EscoSeller.Application.Tests      casos de uso com fakes + teste de dependências da camada
└── EscoSeller.WebApi.IntegrationTests  API em memória (WebApplicationFactory) e, em Database/, banco real:
                                        PostgreSQL 17 via Testcontainers + stub do Supabase + todas as migrations
```

Os testes de `Database/` precisam do **Docker** rodando (localmente, o Docker Desktop; no CI, o runner do GitHub já tem).
Cada teste roda numa transação desfeita ao final, então um teste nunca enxerga os dados de outro.

Configuração comum em `src/back-end/Directory.Build.props` (.NET 10, nullable, avisos como erro, regras de estilo
do `.editorconfig` aplicadas no build — ex.: namespace em arquivo, IDE0161) e versões de pacotes centralizadas em
`Directory.Packages.props`. O `global.json` fixa o SDK 10 e liga o executor de testes
Microsoft.Testing.Platform (exigido pelo xUnit v3 no .NET 10). Nos projetos de teste, nomes com `_` são permitidos
(`tests/.editorconfig`). Os testes de dependências falham se Domain ou Application passarem a usar EF Core,
ASP.NET, Supabase ou outra camada — a regra de ouro acima vira teste.

O `Program.cs` só registra o que já é usado (ProblemDetails, health check, CORS, proxy do Render). Controllers,
autenticação/autorização e OpenAPI entram junto com os primeiros endpoints que precisarem deles (Fase 2), para não
existir configuração sem efeito.

## Bibliotecas

Regra (RNF-06): **só bibliotecas 100% gratuitas com licença permissiva** (MIT, Apache 2.0, BSD, PostgreSQL).
Nada com licença comercial por faturamento, por número de devs ou com telemetria embutida. Antes de adicionar
um pacote novo, confira a licença da **versão** usada (algumas mudaram de licença em versões recentes).

| Uso | Biblioteca | Licença |
|---|---|---|
| ORM | EF Core + Npgsql | MIT / PostgreSQL |
| Nomes `snake_case` no banco | EFCore.NamingConventions | Apache 2.0 |
| Migrations (ferramenta local, `dotnet-tools.json`) | dotnet-ef | MIT |
| Validação | FluentValidation | Apache 2.0 |
| PDF | PDFsharp + MigraDoc (6.x) | MIT |
| QR Code | QRCoder | MIT |
| Imagens | SkiaSharp | MIT |
| E-mail | MailKit | MIT |
| Testes | xUnit v3, Shouldly, NSubstitute (ou fakes escritos à mão), Testcontainers, `Microsoft.AspNetCore.Mvc.Testing` | Apache 2.0 / BSD / MIT |

Descartadas: QuestPDF e ImageSharp (licenças comerciais condicionadas a faturamento), FluentAssertions v8+ (comercial),
Moq (histórico de telemetria).

## Autenticação e autorização

1. O front faz login no **Supabase Auth** e recebe um JWT de vida curta (renovado pelo `supabase-js`).
2. Toda chamada à API envia `Authorization: Bearer <access_token>`.
3. A API valida com `Microsoft.AspNetCore.Authentication.JwtBearer`:
   - assinatura pelas **chaves públicas (JWKS)** do projeto Supabase;
   - `iss` = URL do Auth do projeto, `aud` = `authenticated`, expiração.
   - Confirmar na doc atual do Supabase o endpoint de JWKS e o algoritmo das signing keys.
4. `sub` do token = id do usuário no Supabase. **Admin** = `sub` igual a `store_settings.owner_user_id` (D-43);
   **cliente** = existe `customers.auth_user_id = sub`. Ambos lidos do banco (com cache curto), nunca de claims do token.
   O dono é os dois ao mesmo tempo (D-64). Cliente com `awaiting_link_review` não cria pedidos (RN-22).
5. Políticas: `CustomerOnly`, `AdminOnly`. Todo endpoint de cliente filtra por `customer_id = sub`
   (um cliente nunca acessa dados de outro — testar isso explicitamente).

## Convenções da API

- REST, JSON, rotas em inglês e kebab-case, prefixo `/api`.
- Erros em `application/problem+json` (ProblemDetails) com mensagens em pt-BR para exibição.
- Valores monetários serializados como número decimal com 2 casas; datas `date` como `YYYY-MM-DD`.
- Paginação: `?page=1&pageSize=20`.
- Operações que mexem em estoque/saldo rodam em **transação** e com atualização condicional de
  estoque (`UPDATE ... SET stock = stock - @q WHERE id = @id AND stock >= @q`) para evitar venda acima do estoque.

## Endpoints (rascunho)

### Público / autenticado
| Método | Rota | Requisito |
|---|---|---|
| GET | `/api/health` | — |
| GET | `/api/store-info` | CLI-04 (nome e WhatsApp do vendedor) |

### Cliente (`/api/me/...`)
| Método | Rota | Requisito |
|---|---|---|
| GET/PUT | `/api/me/profile` | CLI-02 |
| GET | `/api/me/balance` | CLI-05 |
| GET | `/api/me/pix` | CLI-03 (BR Code + valor) |
| GET | `/api/me/statement.pdf` | CLI-05, RN-17 |
| POST | `/api/me/payment-receipts` | CLI-06 (multipart) |
| GET | `/api/products` | CLI-07, CLI-08 |
| POST | `/api/me/orders` | CLI-09..11 |
| GET | `/api/me/orders` | CLI-13 |
| PUT | `/api/me/orders/{id}` | CLI-14 |
| POST | `/api/me/orders/{id}/cancel` | CLI-14 |
| POST | `/api/me/orders/{id}/approve` · `/reject` | CLI-12 |
| DELETE | `/api/me/account` | LGPD (ver 07) |

### Admin (`/api/admin/...`)
| Método | Rota | Requisito |
|---|---|---|
| CRUD | `/api/admin/products` | ADM-01, 03, 05 |
| POST/DELETE/PUT | `/api/admin/products/{id}/images` | ADM-02 |
| GET/POST | `/api/admin/products/{id}/stock-movements` | ADM-04, RN-23 |
| GET/POST/PUT | `/api/admin/customers` | ADM-06, ADM-21 |
| GET | `/api/admin/customers/link-reviews` (contas novas aguardando validação do pré-cadastro) | ADM-22 |
| POST | `/api/admin/customers/{id}/link-account` · `/{id}/dismiss-link-review` (ligar · "outra pessoa") | ADM-22 |
| POST | `/api/admin/messages/whatsapp-links` · `/emails` | ADM-07, ADM-08 |
| CRUD | `/api/admin/orders` | ADM-09..11 |
| POST/PUT/DELETE | `/api/admin/payments` | ADM-12 |
| GET/POST | `/api/admin/payment-receipts` · `/{id}/accept` · `/{id}/reject` | ADM-13 |
| POST/PUT/DELETE | `/api/admin/credits` · POST `/api/admin/credits/loyalty` | ADM-14, ADM-15 |
| GET/PUT | `/api/admin/settings` | ADM-16 |
| GET | `/api/admin/metrics?year=` | ADM-17 |
| GET | `/api/admin/calendar?month=` · `/api/admin/calendar/{date}` | ADM-18 |

## Configuração (variáveis de ambiente)

| Variável | Uso |
|---|---|
| `ConnectionStrings__Default` | Postgres do Supabase (via pooler de sessão; ver 08), com `SSL Mode=VerifyFull` e o certificado raiz do Supabase. A partir da Fase 2, com um usuário próprio da API em vez do `postgres` (doc 11, notas) |
| `Supabase__Url` | URL do projeto (JWKS, Storage) |
| `Supabase__ServiceRoleKey` | Storage server-side. **Nunca** vai para o front |
| `Auth__Issuer`, `Auth__Audience` | Validação do JWT |
| `Cors__AllowedOrigins__0`, `__1`... | Domínio(s) do front liberados no CORS (barra no final é removida automaticamente) |
| `PORT` | Porta definida pelo Render (lida em `Program.cs`); local usa 5080 (`launchSettings.json`) |
| `Smtp__Host`, `Smtp__Port`, `Smtp__User`, `Smtp__Password`, `Smtp__From` | E-mail |
