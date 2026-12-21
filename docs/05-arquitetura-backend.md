# 05 — Arquitetura do back-end

## Projetos e responsabilidades

| Projeto | Responsabilidade | Referencia |
|---|---|---|
| `EscoSeller.Domain` | Entidades, enums, regras puras (RN-*, `Money`), exceções de domínio | — |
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

Os testes que usam o banco (`Database/`, `Api/` e o do 409 em `Errors/`) conversam com o mesmo Testcontainers e precisam do
**Docker** rodando (localmente, o Docker Desktop; no CI, o runner do GitHub já tem). Sem ele, esses testes falham
todos com "Docker is either not running".
Em `Database/`, quase todos rodam numa transação desfeita ao final. Os outros gravam de verdade no banco descartável, então
cada um cria os próprios dados e confere só o que criou.

Configuração comum em `src/back-end/Directory.Build.props` (.NET 10, nullable, avisos como erro, regras de estilo
do `.editorconfig` aplicadas no build — ex.: namespace em arquivo, IDE0161) e versões de pacotes centralizadas em
`Directory.Packages.props`, com pinning transitivo ligado para fixar dependências indiretas com falha de segurança
(D-73). O `global.json` fixa o SDK 10 e liga o executor de testes
Microsoft.Testing.Platform (exigido pelo xUnit v3 no .NET 10). Nos projetos de teste, nomes com `_` são permitidos
(`tests/.editorconfig`). Os testes de dependências falham se Domain ou Application passarem a usar EF Core,
ASP.NET, Supabase ou outra camada — a regra de ouro acima vira teste.

O `Program.cs` só registra o que já é usado: ProblemDetails e erros de regra, health check, CORS, proxy do Render,
banco, autenticação, autorização e casos de uso, cada grupo num método de extensão em `Configuration/`. Os endpoints
são **Minimal APIs**, um arquivo por área em `Endpoints/` (ex.: `MeEndpoints.cs`), sem controllers; a política de
acesso fica no grupo de rotas (`/api/me` inteiro exige `CustomerOnly`) (D-70). OpenAPI entra quando tiver quem o use.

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
| Imagens | SkiaSharp (com `SkiaSharp.NativeAssets.Linux.NoDependencies`, que roda no Docker sem fontconfig) | MIT |
| E-mail | MailKit | MIT |
| Testes | xUnit v3, Shouldly, NSubstitute (ou fakes escritos à mão), Testcontainers, `Microsoft.AspNetCore.Mvc.Testing` | Apache 2.0 / BSD / MIT |

Descartadas: QuestPDF e ImageSharp (licenças comerciais condicionadas a faturamento), FluentAssertions v8+ (comercial),
Moq (histórico de telemetria).

## Autenticação e autorização

1. O front faz login no **Supabase Auth** e recebe um JWT de vida curta (renovado pelo `@supabase/auth-js`).
2. Toda chamada à API envia `Authorization: Bearer <access_token>`.
3. A API valida com `Microsoft.AspNetCore.Authentication.JwtBearer` (`Configuration/AuthenticationSetup.cs`):
   - assinatura pelas **chaves públicas (JWKS)** do projeto, baixadas e renovadas pelo próprio handler a partir de
     `<Supabase__Url>/auth/v1/.well-known/openid-configuration`, a cada **1 hora** (o padrão seria 12 h). Depois de
     revogar uma chave no painel do Supabase, reinicie a API no Render para ela parar de aceitar tokens antigos na
     hora. O projeto assina com **ES256** (EC P-256, conferido em 2026-12-06). A API aceita só algoritmos assimétricos (ES256/RS256): não precisa de segredo, e um token
     assinado com segredo compartilhado (HS256) é recusado;
   - `iss` = `<Supabase__Url>/auth/v1`, `aud` = `authenticated`, expiração (tolerância de 30 s);
   - login anônimo (`is_anonymous`) é recusado, mesmo que alguém o ligue no painel por engano.
4. `sub` do token = id do usuário no Supabase. **Admin** = `sub` igual a `store_settings.owner_user_id` (D-43);
   **cliente** = existe `customers.auth_user_id = sub`, não anonimizado. Ambos lidos do banco **a cada requisição**
   (uma leitura só, dividida entre a política e o caso de uso), nunca de claims do token: uma decisão do dono vale
   na hora (D-69). O dono é os dois ao mesmo tempo (D-64). Cliente com `awaiting_link_review` não cria pedidos (RN-22).
5. Políticas: `CustomerOnly`, `AdminOnly` (`Authorization/`). **Fechado por padrão:** endpoint sem regra própria
   exige login; o que for público declara `AllowAnonymous` (hoje, só `/api/health`). Todo endpoint de cliente filtra
   pelo `sub` do token, nunca por um id na URL (um cliente nunca acessa dados de outro — testado em
   `ProfileEndpointsTests`).
6. Entrada inválida (FluentValidation) e regra quebrada (`DomainRuleException`) viram 400 em ProblemDetails, com as
   mensagens por campo em camelCase (`Errors/RuleViolationHandler.cs`).

## Convenções da API

- REST, JSON, rotas em inglês e kebab-case, prefixo `/api`.
- Erros em `application/problem+json` (ProblemDetails) com mensagens em pt-BR para exibição.
- Valores monetários serializados como número decimal com 2 casas; datas `date` como `YYYY-MM-DD`.
- Enums como texto em `snake_case`, iguais aos do banco (`draft`, `awaiting_customer_approval`).
- **Editar um produto devolve a versão que estava na tela (D-82, doc 04):** a leitura traz `updatedAt`, e os dois PUTs
  (dados e status) o mandam de volta em `expectedUpdatedAt`. Se o produto mudou depois disso, ou se o campo não veio, a
  resposta é 409 com o aviso para recarregar. O front devolve o **texto** que recebeu, sem converter em data: o `Date` do
  JavaScript corta os microssegundos, e a comparação falharia sempre. Cada resposta já traz o `updatedAt` para o próximo
  salvamento. Pedidos, pagamentos e créditos seguem o mesmo contrato quando chegarem.
- **A correção de estoque devolve o estoque que a tela mostrava (D-83):** em `expectedStockQuantity`, o de antes da
  contagem. Se o estoque já é o total contado, a resposta é 400 ("O estoque já é N."); se ele não é mais o que a tela
  mostrava, é 409 e nada é gravado.
- Paginação: `?page=1&pageSize=20` (no máximo 100), com a resposta `{ items, totalCount }`.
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
| GET/PUT | `/api/me/profile` (nome, e-mail, telefone, `isOwner`, `isAwaitingLinkReview`; o PUT muda nome e telefone) | CLI-02 |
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
| DELETE | `/api/me/account` | LGPD, RN-19 (Fase 6, D-68) |

### Admin (`/api/admin/...`)
| Método | Rota | Requisito |
|---|---|---|
| GET/POST | `/api/admin/products` (a lista traz todos, por nome) | ADM-01 |
| GET/PUT/DELETE | `/api/admin/products/{id}` (o DELETE responde se o produto foi excluído ou descontinuado) | ADM-01, ADM-05, RN-03 |
| PUT | `/api/admin/products/{id}/status` | ADM-03, RN-01 |
| POST | `/api/admin/products/{id}/images` (o corpo é o próprio arquivo da foto, não JSON; responde o produto) | ADM-02, RN-24 |
| PUT | `/api/admin/products/{id}/images` (`{ imageIds }`: todas as fotos, a capa primeiro; se não forem as fotos atuais, 409) | ADM-02 |
| DELETE | `/api/admin/products/{id}/images/{imageId}` (foto que já não existe responde o produto como está) | ADM-02, RN-24 |
| GET | `/api/admin/products/{id}/stock-movements?page=&pageSize=` | ADM-04, RN-23 |
| POST | `/api/admin/products/{id}/stock-adjustments` (correção: `{ countedQuantity, expectedStockQuantity, notes }`, a API grava a diferença, D-83) | ADM-04, RN-23 |
| POST | `/api/admin/stock/production` (vários produtos, tudo ou nada) | ADM-04, RN-23 |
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
| `ConnectionStrings__Default` | Postgres do Supabase pelo pooler de sessão, com o usuário da API (`escoseller_api.<projeto>`) e `SSL Mode=VerifyFull` (modelo no doc 08). Em produção a API não sobe sem `VerifyFull`; sem `Root Certificate`, usa o certificado raiz do Supabase que vai junto da API (`Certificates/`, válido até 26/04/2031) |
| `Supabase__Url` | URL do projeto (`https://<projeto>.supabase.co`): dela saem o emissor do token e as chaves (JWKS). Obrigatória em produção |
| `Auth__Audience` | Opcional; padrão `authenticated` |
| `Supabase__SecretKey` | *Secret key* própria da API (`sb_secret_…`, D-87): grava e apaga as fotos no Storage; na Fase 6, também a exclusão de conta. Obrigatória em produção. **Nunca** vai para o front |
| `Cors__AllowedOrigins__0`, `__1`... | Domínio(s) do front liberados no CORS (barra no final é removida automaticamente) |
| `PORT` | Porta definida pelo Render (lida em `Program.cs`); local usa 5080 (`launchSettings.json`) |
| `Smtp__Host`, `Smtp__Port`, `Smtp__User`, `Smtp__Password`, `Smtp__From` | E-mail |
