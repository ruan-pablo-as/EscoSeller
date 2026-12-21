# 04 — Modelo de dados (v2)

> Status: **v2 aprovada pelo dono em 2026-11-22** (D-38 a D-43). Base para as migrations da Fase 1.

## Princípios

- **Conciso, sem robustez desnecessária.** Cada tabela existe porque guarda algo que não dá para obter de outra.
- Schema `public` para as tabelas do sistema; `auth.users` é do Supabase e só é referenciada pelo `id`.
- Chaves primárias `uuid` (`gen_random_uuid()`), exceto `store_settings` (linha única).
- Dinheiro em `numeric(10,2)`; quantidades em `integer`.
- Enums como `text` + `check` (mais fácil de evoluir com EF Core do que enum nativo do Postgres).
- Toda tabela tem `created_at`, exceto `order_items` (vale o do pedido) e `store_settings` (só `updated_at`); tabelas
  editáveis têm `updated_at`, preenchido pela própria entidade a cada edição. Movimentação de estoque não é edição: não
  muda o `updated_at` do produto.
- `created_by` guarda o id do login de quem lançou o registro (o dono ou o próprio cliente). É obrigatório e não tem
  FK: o histórico continua válido mesmo depois que um login é excluído (RN-19).
- **Padrão "saldo + extrato"** (D-39): valores lidos com frequência ficam gravados (`customers.balance`,
  `products.stock_quantity`), e as tabelas de movimentação explicam de onde eles vieram. Toda operação que altera
  o saldo/estoque atualiza os dois **na mesma transação**.

## Diagrama

```mermaid
erDiagram
    AUTH_USERS |o--o| CUSTOMERS : "auth_user_id"
    AUTH_USERS ||--o| STORE_SETTINGS : "owner_user_id"
    CUSTOMERS ||--o{ ORDERS : "customer_id"
    CUSTOMERS ||--o{ PAYMENTS : "customer_id"
    CUSTOMERS ||--o{ CREDITS : "customer_id"
    CUSTOMERS ||--o{ PAYMENT_RECEIPTS : "customer_id"
    PRODUCTS ||--o{ PRODUCT_IMAGES : "product_id"
    PRODUCTS ||--o{ ORDER_ITEMS : "product_id"
    PRODUCTS ||--o{ STOCK_MOVEMENTS : "product_id"
    PRODUCTS |o--o{ CREDITS : "product_id (loyalty)"
    ORDERS ||--|{ ORDER_ITEMS : "order_id"
    ORDERS |o--o{ STOCK_MOVEMENTS : "order_id"
    PAYMENT_RECEIPTS |o--o| PAYMENTS : "payment_id"

    AUTH_USERS {
        uuid id PK "gerenciada pelo Supabase"
    }
    CUSTOMERS {
        uuid id PK
        uuid auth_user_id FK "nullable: cliente sem conta"
        text full_name
        text email "nullable; vazio no pré-cadastro; sincronizado com o login"
        text phone "só dígitos com DDI, ex.: 5541999999999"
        numeric balance "negativo = deve (RN-10)"
        boolean awaiting_link_review "conta nova aguardando o dono validar o pré-cadastro (RN-22)"
        timestamptz anonymized_at "RN-19"
        timestamptz created_at
        timestamptz updated_at
    }
    PRODUCTS {
        uuid id PK
        text code UK "EC001 (RN-20)"
        text name
        text description
        numeric unit_price
        int stock_quantity
        bool made_to_order "RN-21"
        text status "draft | active | inactive | discontinued"
        timestamptz created_at
        timestamptz updated_at
    }
    PRODUCT_IMAGES {
        uuid id PK
        uuid product_id FK
        text storage_path
        int sort_order "0 = capa"
        timestamptz created_at
    }
    STOCK_MOVEMENTS {
        uuid id PK
        uuid product_id FK
        int quantity_change "com sinal: +24 produção, -2 venda"
        text reason "production | sale | cancellation | adjustment"
        uuid order_id FK "nullable"
        text notes
        uuid created_by "auth.users.id"
        timestamptz created_at
    }
    ORDERS {
        uuid id PK
        uuid customer_id FK
        uuid created_by "auth.users.id"
        text origin "customer | admin"
        text status "awaiting_customer_approval | confirmed | rejected | cancelled"
        text notes
        numeric total_amount
        timestamptz confirmed_at
        timestamptz cancelled_at
        timestamptz created_at
        timestamptz updated_at
    }
    ORDER_ITEMS {
        uuid id PK
        uuid order_id FK
        uuid product_id FK
        text product_name "snapshot"
        numeric unit_price "snapshot"
        int quantity
        date delivery_date
        bool requires_owner_contact "RN-18"
    }
    PAYMENTS {
        uuid id PK
        uuid customer_id FK
        numeric amount
        timestamptz paid_at
        text method "pix | cash | other"
        text notes
        uuid created_by "auth.users.id"
        timestamptz created_at
        timestamptz updated_at
    }
    CREDITS {
        uuid id PK
        uuid customer_id FK
        numeric amount
        text reason "loyalty | adjustment | other"
        uuid product_id FK "nullable (loyalty)"
        text notes
        uuid created_by "auth.users.id"
        timestamptz created_at
        timestamptz updated_at
    }
    PAYMENT_RECEIPTS {
        uuid id PK
        uuid customer_id FK
        text storage_path "nullable: arquivo removido após 90 dias"
        numeric informed_amount
        text notes
        text status "pending | accepted | rejected"
        uuid payment_id FK "nullable"
        timestamptz reviewed_at
        timestamptz file_deleted_at
        timestamptz created_at
    }
    STORE_SETTINGS {
        smallint id PK "sempre 1"
        uuid owner_user_id FK "o admin (D-43)"
        text pix_key
        text pix_merchant_name "até 25 caracteres (BR Code)"
        text pix_merchant_city "até 15 caracteres (BR Code)"
        text pix_holder_name "nome do titular exibido pelo banco"
        text whatsapp_phone
        text contact_display_name
        text admin_notification_email
        int_array restricted_weekdays "padrão {0,1,6}"
        timestamptz updated_at
    }
```

## Tabelas — o que cada uma guarda

| Tabela | Guarda | Observação |
|---|---|---|
| `customers` | Clientes, **com ou sem conta** | `auth_user_id` vazio = pré-cadastro do dono, só nome e telefone (ex.: comprou no corredor). O login do dono também tem um cliente (D-64) |
| `products` | Catálogo e estoque atual | `stock_quantity` é o "saldo" do estoque |
| `product_images` | Fotos de cada produto (até 6, RN-24) | A capa é a de `sort_order = 0`; `storage_path` = `<product_id>/<nome aleatório>.webp` no bucket `product-images` |
| `stock_movements` | "Extrato" do estoque: cada entrada/saída | Σ `quantity_change` = `stock_quantity` |
| `orders` | Pedidos | `total_amount` documenta o débito no saldo |
| `order_items` | Itens com data de recebimento | Preço e nome congelados (RN-04) |
| `payments` | Pagamentos recebidos | Base das métricas "recebido" (RN-15) |
| `credits` | Créditos concedidos e o motivo | Fidelidade guarda o produto resgatado |
| `payment_receipts` | Comprovantes Pix enviados | Arquivo apagado 90 dias após a análise; o registro fica |
| `store_settings` | Configuração da loja (linha única) | Inclui quem é o admin |

## Restrições importantes

| Tabela | Restrição |
|---|---|
| `customers` | `auth_user_id unique` (quando preenchido), `references auth.users on delete set null`; e-mail único sem diferenciar maiúsculas (`unique index on lower(email) where email is not null`); `balance` default `0` |
| `products` | `unit_price >= 0`; `stock_quantity >= 0`; `code` único e sequencial (`EC` + pelo menos 3 dígitos, via sequence `product_code_seq`: `EC001`…`EC999`, `EC1000`); `made_to_order` default `false` |
| `product_images` | `unique (product_id, sort_order)`; apagadas junto com o produto (`on delete cascade`) |
| `stock_movements` | `quantity_change <> 0`; `product_id on delete cascade` (só ocorre com produto nunca vendido, RN-03); `order_id on delete set null` |
| `orders` | `customer_id on delete restrict` (histórico nunca some) |
| `order_items` | `quantity > 0`; `product_id on delete restrict` (RN-03); apagados junto com o pedido |
| `payments`, `credits` | `amount > 0`; `customer_id on delete restrict` |
| `credits` | `product_id on delete restrict`: o produto dado em fidelidade fica no histórico (é descontinuado, nunca excluído, RN-03) |
| `payment_receipts` | `informed_amount > 0`; `payment_id` preenchido **se e somente se** `status = 'accepted'`; FK composta `(payment_id, customer_id)` → `payments (id, customer_id)`: o comprovante só aponta para pagamento do **mesmo cliente**, e um pagamento vem de no máximo um comprovante (índice único); `on delete restrict`: para excluir o pagamento, a API primeiro devolve o comprovante para `pending`, na mesma transação (RN-13) |
| `store_settings` | `check (id = 1)`; `restricted_weekdays` com valores 0–6 (0 = domingo) |

## Consistência do "saldo + extrato"

Verdade de referência, usada em teste de integração e numa consulta de conferência:

```sql
-- saldo do cliente
balance = Σ payments.amount + Σ credits.amount − Σ orders.total_amount (status = 'confirmed')
-- estoque do produto
stock_quantity = Σ stock_movements.quantity_change
```

- Atualizações sempre relativas e atômicas: `set balance = balance + @delta`, `set stock_quantity = stock_quantity - @q where stock_quantity >= @q`.
- **Correção pelo total contado (D-83):** também relativa (`set stock_quantity = stock_quantity + @diferença`), mas só
  grava `where stock_quantity = @estoque_que_a_tela_mostrou`. Se uma venda ou uma produção entrou enquanto o dono
  contava, nada é gravado e a tela pede para contar de novo.
- **Uma edição nunca desfaz outra em silêncio** (D-82), em `orders`, `products`, `payments` e `credits`: quem salva por
  último recebe um aviso em vez de sobrescrever. São duas proteções:
  - **página aberta antes da outra edição** (ex.: celular e computador): a tela devolve o `updated_at` que recebeu, e a API
    recusa se o registro já tem outro;
  - **duas requisições ao mesmo tempo:** concorrência otimista, com o `xmin` do Postgres como token no EF Core.

  Remover um produto fica de fora de propósito: é uma ação confirmada na tela, e produto com histórico nunca é apagado.

## Situação de pagamento por pedido

Não é gravada. O Domain calcula (`OrderPaymentAllocator`): soma pagamentos + créditos do cliente e distribui pelos
pedidos `confirmed` do mais antigo (`confirmed_at`) para o mais novo. Cada pedido sai como `open`, `partially_paid` ou
`paid` com o valor quitado. Base do bloqueio de edição de pedido pago (RN-08), da lista "Minhas compras" e do PDF (RN-17).

## Índices previstos

- `customers (lower(email))`, `customers (phone)`
- `orders (customer_id, status)`, `orders (confirmed_at)`
- `order_items (order_id)`, `order_items (delivery_date)`
- `stock_movements (product_id, created_at)`
- `payments (customer_id, paid_at)`, `credits (customer_id, created_at)`
- `payment_receipts (status)`

## Automação no banco (triggers em `auth.users`)

| Quando | O que faz |
|---|---|
| E-mail confirmado (`email_confirmed_at` passa a ter valor) | **Cria** o `customer` do login com nome, e-mail e telefone de `raw_user_meta_data`. **Nunca liga** a um pré-cadastro: se o telefone bater com o de um `customer` sem conta e não anonimizado, o cliente novo nasce com `awaiting_link_review = true` e espera a decisão do dono (RN-22, ADM-22). Roda uma vez por login: confirmar de novo não cria outro cliente |
| E-mail alterado e confirmado | Atualiza `customers.email` |

- **Nome e telefone vêm do formulário de cadastro: nunca confiar neles como chegam.**
  - Nome: sem caracteres de controle, sem espaços nas pontas e com no máximo 120 caracteres. Se vier vazio, usa a
    parte do e-mail antes do `@`; em último caso, "Cliente". Nas telas, PDFs e exportações, sempre tratado como texto
    (nunca como HTML, link ou fórmula de planilha).
  - Telefone: só dígitos e com DDI. Zeros no começo são prefixo de discagem (`041…`, `0055…`) e saem. Se sobrar só
    DDD + número (10 ou 11 dígitos), o trigger acrescenta o `55`; com DDI, precisa ter 12 ou 13 dígitos e começar com
    `55`. Fora disso, o telefone fica vazio. A API e o front usam a mesma regra.
- Funções: `private.create_customer_for_auth_user()` e `private.sync_customer_email_from_auth_user()`,
  triggers `customers_create_on_confirmed_login` e `customers_sync_email_on_login_email_change`.
  Ficam no schema `private`, que a Data API do Supabase não expõe, com `security definer` e `search_path` vazio
  (todo nome no corpo da função vem com o schema, ex.: `public.customers`).
- **A ligação com o pré-cadastro é sempre do dono (D-63).** O trigger só marca a suspeita (`awaiting_link_review`)
  comparando o telefone, que é exato (mesmo formato com DDI dos dois lados): a API grava o telefone do pré-cadastro
  com a mesma regra do trigger. A sugestão é avaliada **uma vez**, quando a conta é confirmada: um pré-cadastro feito
  depois não bloqueia uma conta que já existe (o dono liga manualmente, se quiser).
- O cliente só é criado depois do e-mail confirmado, então a confirmação de e-mail precisa ficar **ligada** no
  Supabase Auth (doc 08).
- **Um cadastro nunca é bloqueado pelos triggers (D-58):**
  - e-mail já em uso por outro cliente → o cliente novo é criado sem e-mail (e a troca de e-mail não é copiada),
    para o dono resolver manualmente;
  - login sem e-mail → nada acontece;
  - qualquer erro inesperado vira um *warning* no log do Postgres, só com o id do login e o código do erro
    (`sqlstate`), porque a mensagem poderia conter o e-mail. O login fica sem cliente e o dono resolve (ADM-22).
- Sem views no MVP: consultas de calendário e métricas ficam na aplicação.

## RLS (Row Level Security) e Data API fechada

- **RLS ativo em todas as tabelas de `public`** (inclusive `__EFMigrationsHistory`), e a **única política** de cada
  tabela é a do usuário da API. Efeito: a Data API do Supabase (acessível com a chave pública) não lê nem grava nada.
- **Usuário da API (`escoseller_api`, D-65):** a migration `ApiDatabaseRole` cria o papel **sem login** e sem
  poderes especiais (sem `superuser`, `bypassrls`, `createrole`); o dono liga o login e define a senha no SQL Editor
  (doc 08), então nenhuma senha entra no repositório. O papel tem:
  - `select/insert/update/delete` nas tabelas do negócio e uso das sequências, pela política `api_full_access`;
  - em `store_settings`, só leitura e `update` das colunas editáveis: **não altera `owner_user_id`** (o dono só
    muda por SQL, doc 07), não cria nem apaga a linha;
  - nada em `__EFMigrationsHistory`, no schema `auth` nem nas funções de `private`; não cria tabelas.
  
  A autorização por cliente/dono fica no código (ver 05 e 07). **Tabela nova:** a migration dela precisa dar o
  `grant` e criar a política `api_full_access`; o teste `ApiDatabaseRoleTests` falha se isso for esquecido.
- Além do RLS, a migration revoga os privilégios de `anon`, `authenticated` e `service_role` sobre tabelas,
  sequências e funções de `public` — inclusive para objetos criados no futuro (`alter default privileges`) — e sobre
  o schema `private`. As funções de `private` também não podem ser executadas por `PUBLIC`. Defesa em dobro.
- **Funções novas:** criar em `private`. Se alguma precisar ficar em `public`, revogar `execute` de `public` na mesma
  migration: o PostgreSQL libera funções novas para todos por padrão. O teste `DataApiLockDownTests` falha se isso
  for esquecido.
- A migration roda como `postgres` e só controla os objetos que esse papel cria; os padrões internos do Supabase
  (papel `supabase_admin`) continuam como estão. Por isso o doc 08 também manda **desligar a Data API** no painel.

## Storage (Supabase)

| Bucket | Visibilidade | Conteúdo |
|---|---|---|
| `product-images` | Público (leitura) | Fotos dos produtos, já convertidas pela API: WebP de até 800 px, sem metadados (D-85). Limite de 1 MB e só `image/webp` no bucket |
| `payment-receipts` | **Privado** | Comprovantes; acesso só via URL assinada gerada pela API; arquivo removido 90 dias após `reviewed_at` |
| `brand-assets` | Público (leitura) | Logo, mascote e ícones da marca, enviados manualmente pelo dono (D-35); fora do git |

- Cada foto tem um nome aleatório que nunca se repete, então o arquivo nunca muda. Mesmo assim o cache é de um dia: no
  plano gratuito, apagar o arquivo não limpa a cópia da CDN, que continua no ar até o cache vencer (D-85). A API grava com uma *secret key* própria, que ignora as políticas do Storage; o bucket não tem política de
  escrita para `anon` nem `authenticated` (D-87).
- Ordem das fotos: `sort_order` é único em cada produto, então trocar duas posições de uma vez colidiria no meio. A API
  primeiro move todas para posições negativas e depois grava cada uma no lugar novo, na mesma transação.
- Se o Storage falhar ao apagar um arquivo, a foto já saiu do produto: o arquivo só ocupa espaço, e o log da API
  registra o caminho dele.

Remoção dos comprovantes vencidos: feita pela API quando o admin abre a lista de comprovantes (sem agendador extra).
Futuro: mover os comprovantes para um armazenamento pessoal do dono.

## Migrations

- **EF Core migrations** em `EscoSeller.Infra.Data/Migrations`, aplicadas manualmente pelo dono com um script SQL
  idempotente gerado pelo `dotnet ef` e executado no SQL Editor do Supabase (passo a passo no doc 08).
  - `InitialSchema`: gerada pelo EF a partir das entidades e configurações (`Configurations/`).
  - `SupabaseIntegration`: SQL escrito à mão para o que o EF não modela — FKs para `auth.users`, triggers,
    índice único em `lower(email)`, a linha única de `store_settings`, RLS e revogação de privilégios.
  - `ApiDatabaseRole` (Fase 2): o usuário da API, seus privilégios e as políticas de RLS dele (seção acima).
  - `PhoneWithoutDialingPrefix` (Fase 2): o trigger de cadastro passa a tirar os zeros de discagem e a exigir o `55`
    em telefones com DDI, a mesma regra da API. O `Down` volta à regra anterior.
  - `DraftProductStatus` (Fase 3): `products.status` passa a aceitar `draft` (D-78). O `Down` descontinua os rascunhos,
    para nenhum aparecer para os clientes.
- **Voltar atrás (`Down`)** da `SupabaseIntegration` remove triggers, funções, o schema `private`, as FKs para
  `auth.users` e o índice de e-mail, mas **mantém** o RLS, os privilégios revogados e a linha de `store_settings`:
  voltar uma migration nunca pode abrir a Data API nem apagar a configuração da loja. O `Down` da `InitialSchema`
  apaga as tabelas **com os dados**: em produção, só com backup recente.
- Nomes de tabelas e colunas em `snake_case` automaticamente (`EFCore.NamingConventions`); enums gravados como texto
  em `snake_case` (`awaiting_customer_approval`), com `check` gerado a partir do próprio enum.
- Concorrência otimista: `uint Version` mapeado para a coluna de sistema `xmin` (`IsRowVersion`).
- O schema `auth` é excluído do modelo do EF. Nos testes, um "stub" recria só o que as migrations usam dele.
- Os buckets do Storage são criados pelo painel do Supabase, não por migration.

## Scripts (`src/back-end/database/`)

| Arquivo | Uso |
|---|---|
| `check-consistency.sql` | Conferência do "saldo + extrato": lista clientes e produtos cujo valor gravado não bate com as movimentações. Nenhuma linha = tudo certo. Só leitura, pode rodar em produção (SQL Editor do Supabase) |
| `seed-development.sql` | Dados fictícios para desenvolvimento local e testes. **Nunca** rodar em produção |
