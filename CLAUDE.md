# Escobar Cookies — EscoSeller

Sistema de vendas da **Escobar Cookies**: o dono (único administrador) gerencia produtos, estoque,
pedidos, pagamentos e créditos; os clientes (colegas de trabalho, em sua maioria) montam pedidos
com data de recebimento por item, acompanham o saldo devedor e pagam via Pix.

> Estado atual: **Fase 2 em andamento** — front no Netlify (`https://escoseller.netlify.app`), API no Render
> (`https://escoseller.onrender.com`) e modelo de dados aplicado no Supabase. O código de autenticação e conta está
> na branch `feat/fase-2-autenticacao-e-conta`; depois do merge, o dono aplica os passos de "Fase 2" do doc 08.
> Siga o roadmap (`docs/09-roadmap.md`) e só avance de fase quando o usuário pedir.
>
> Verificação: front `npm run check && npm run build` em `src/front-end`; back-end `dotnet build && dotnet test` em
> `src/back-end`, com o Docker Desktop aberto (os testes de banco e de API usam Testcontainers).

## Stack (decidida)

| Camada | Tecnologia | Hospedagem |
|---|---|---|
| Front-end | React + Vite + TypeScript, React Aria Components + Tailwind | Netlify |
| Back-end | ASP.NET Core (.NET 10 LTS), EF Core + Npgsql | Render (Docker) |
| Banco | PostgreSQL do Supabase | Supabase |
| Autenticação | Supabase Auth (JWT validado pela API) | Supabase |
| Arquivos | Supabase Storage (imagens de produto, comprovantes) | Supabase |
| E-mail | SMTP do Brevo (remetente verificado, sem domínio próprio) | externo |

## Estrutura de pastas

```
src/
├── front-end/                          React + Vite (Netlify)
└── back-end/
    ├── EscoSeller.WebApi               Controllers/endpoints, auth, DI (composition root)
    ├── EscoSeller.Application          Casos de uso, DTOs, validações, interfaces de portas
    ├── EscoSeller.Domain               Entidades, enums, regras de negócio puras
    ├── EscoSeller.Infra.Data           EF Core, DbContext, migrations, repositórios
    ├── EscoSeller.Infra.ExternalServices  Supabase Storage, SMTP, (futuro) WhatsApp
    ├── EscoSeller.Infra.Artifacts      PDF, Pix BR Code/QR, processamento de imagem
    └── tests/                          Domain.Tests, Application.Tests, WebApi.IntegrationTests
```

Detalhes e regras de dependência entre camadas: [docs/05-arquitetura-backend.md](docs/05-arquitetura-backend.md).

## Documentação — fonte única da verdade

Leia o documento da sua área **antes** de agir. Se uma decisão mudar, atualize o doc correspondente
no mesmo trabalho (e registre em `docs/11-decisoes-e-pendencias.md`).

| Doc | Conteúdo |
|---|---|
| [01-visao-geral](docs/01-visao-geral.md) | Contexto do negócio, arquitetura, fluxo de requisições |
| [02-requisitos](docs/02-requisitos.md) | Funcionalidades do admin e do cliente (IDs `ADM-*`, `CLI-*`) |
| [03-regras-de-negocio](docs/03-regras-de-negocio.md) | Status de produto, ciclo do pedido, saldo, pagamentos, créditos, estoque |
| [04-modelo-de-dados](docs/04-modelo-de-dados.md) | Diagrama ER (Mermaid), tabelas, views, RLS |
| [05-arquitetura-backend](docs/05-arquitetura-backend.md) | Camadas, dependências, autenticação, endpoints |
| [06-frontend-e-identidade-visual](docs/06-frontend-e-identidade-visual.md) | Paleta, tipografia, telas, componentes |
| [07-seguranca-e-lgpd](docs/07-seguranca-e-lgpd.md) | Auth, autorização, dados pessoais, segredos |
| [08-infra-e-deploy](docs/08-infra-e-deploy.md) | Netlify, Render, Supabase, variáveis de ambiente, CI |
| [09-roadmap](docs/09-roadmap.md) | Fases de desenvolvimento e critérios de pronto |
| [10-referencias-externas](docs/10-referencias-externas.md) | Padrões observados em sistemas semelhantes (sem nomeá-los) |
| [11-decisoes-e-pendencias](docs/11-decisoes-e-pendencias.md) | Decisões tomadas (ADR) e perguntas em aberto |
| [12-padroes-de-codigo](docs/12-padroes-de-codigo.md) | Legibilidade para júnior+, nomes, glossário, comentários, testes |

Imagens da marca: `docs/identidade-visual/` — **só locais, fora do git** (D-35). No site, vêm do bucket `brand-assets`.
Licença do código: Apache 2.0, com a marca excluída (D-36).

## Agentes (`.claude/agents/`)

| Agente | Quando usar |
|---|---|
| `requirements-analyst` | Refinar requisitos, regras, histórias e manter `docs/` coerente |
| `database-architect` | Modelo de dados, migrations, views, RLS, Supabase |
| `backend-dotnet` | Implementar as camadas `EscoSeller.*` |
| `frontend-react` | Telas, componentes, identidade visual, integração com a API |
| `code-reviewer` | Revisar toda entrega de código: legibilidade para júnior+ sem depender de comentários, corretude, arquitetura (somente leitura) |
| `security-reviewer` | Revisar auth, autorização, LGPD, segredos (somente leitura) |
| `qa-tester` | Estratégia e escrita de testes, critérios de aceite |
| `devops` | Docker, Render, Netlify, Supabase, variáveis de ambiente, CI/CD |

**Fluxo de uma tarefa (código ou docs):**
1. Criar uma branch a partir da `main` atualizada: `feat/…`, `fix/…`, `docs/…`, `chore/…`, `ci/…`
   (ex.: `feat/ADM-03-status-do-produto`). **Nunca** commitar nem dar push direto na `main` — ela é protegida no
   GitHub (exige PR e CI verde), e o fluxo vale mesmo se a proteção estiver desligada.
2. Implementar → rodar as verificações → revisão do `code-reviewer` → revisão do `security-reviewer` se tocar
   auth, dados pessoais, uploads ou dinheiro.
3. Commit e push **da branch** só quando o dono pedir; depois, abrir o PR para a `main`
   (`https://github.com/ruan-pablo-as/EscoSeller/compare/main...<branch>`). O merge é do dono.

## Convenções

- **Idioma:** código, tabelas, colunas e rotas em **inglês**; textos da interface, docs e mensagens de commit em
  **português (pt-BR)** (D-51). Commits separados por contexto, com prefixo convencional (`feat`, `fix`, `docs`,
  `chore`, `ci`, `test`) e escopo quando ajudar: `feat(front-end): adiciona vitrine de produtos`.
  README bilíngue: `README.md` (inglês) + `README.pt-BR.md` — mantenha os dois em sincronia (D-37).
- **Dinheiro:** `numeric(10,2)` no banco e `decimal` no C#. Nunca `float`/`double`. Formatar como `R$ 1.234,56`.
- **Datas:** `timestamptz` em UTC no banco; exibir em `America/Sao_Paulo`. Data de recebimento é `date` (sem hora).
- **Repositório público:** tudo que entra no git (inclusive histórico e logs do CI) é visível. Ver docs/08.
- **Front em peças:** `styles → components/ui → features → pages`; cores só por token semântico; base de
  componentes React Aria Components + Tailwind (D-32); outras libs de UI só com aprovação do dono (docs/06).
- **Segredos:** nunca no repositório. Só em variáveis de ambiente das plataformas; `.env.example` sem valores reais.
- **O front nunca fala direto com o banco.** Ele usa o Supabase apenas para Auth; todo dado passa pela API.
- **Regra de negócio mora no Domain/Application**, nunca em controller nem em componente React.
- **Legibilidade:** um dev júnior+ deve entender o código sem depender de comentários. Comentário só explica *por quê*,
  nunca *o quê*. Nomes do glossário e heurísticas em [docs/12](docs/12-padroes-de-codigo.md).
- **Bibliotecas e ferramentas (inclusive de CI):** só 100% gratuitas e de licença permissiva (MIT/Apache/BSD).
  Ex.: SkiaSharp, Shouldly, PDFsharp-MigraDoc, gitleaks CLI.
- **Saldo do cliente:** negativo = deve, zero = em dia, positivo = crédito (RN-10).
- **Marca fora do código:** nunca versionar logo, mascote ou artes; nome da loja e imagens vêm de `VITE_BRAND_NAME` e
  `VITE_BRAND_ASSETS_URL` (via `lib/brand.ts`).
- **Referências externas:** nunca nomear sites ou sistemas de terceiros nos docs ou no código; citar só como "referências externas".
- Não versionar dados pessoais reais (nomes, telefones, chave Pix) em docs, seeds ou testes.
