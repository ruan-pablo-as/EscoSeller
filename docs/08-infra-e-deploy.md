# 08 — Infraestrutura e deploy

## Repositório — público (D-28)
- Monorepo **público** no GitHub (ferramenta da empresa + portfólio/modelo para outros devs); branch principal `main` (deploy automático).
- Fluxo: branch por funcionalidade (`feat/ADM-03-product-status`) → PR → CI verde → merge.
- `.gitignore` cobrindo `bin/`, `obj/`, `node_modules/`, `dist/`, `.env*` (exceto `.env.example`).

### Segurança de repositório público
A segurança não depende do código ser secreto: depende de **nenhum segredo nem dado pessoal entrar no git** e de a
autorização da API estar correta. Configurações obrigatórias:

| Item | Como |
|---|---|
| Segredos fora do git | Só nas plataformas e em GitHub Secrets. Histórico do git é permanente: segredo commitado = segredo vazado (trocar na hora) |
| Bloqueio de push com segredo | Ativar **Secret scanning + Push protection** (grátis em repo público) |
| Varredura local/CI | **gitleaks CLI** (MIT) no workflow `secret-scan`, com checksum verificado; localmente, opcional: `gitleaks git` antes de cada push. **Não** usar o `gitleaks-action` (licença proprietária desde a v2, fere RNF-06) |
| Análise de código | **CodeQL** (grátis em repo público; C# e TypeScript) — ativar em Settings → Code security → CodeQL → *Default setup* (sem workflow para manter) |
| Dependências | **Dependabot** (alertas e PRs de atualização) |
| Scripts de instalação | O npm do Node 26 bloqueia scripts de instalação de pacotes de terceiros. Cada pacote que pedir um script precisa de decisão registrada em `allowScripts` no `package.json`: `npm install-scripts ls` lista os pendentes; negar é o padrão (hoje: `esbuild`, cujo binário já vem em pacote próprio) e só aprovar com motivo |
| `main` protegida | Exigir PR + CI verde; sem push direto; sem force-push |
| Actions com forks | Nunca usar `pull_request_target` com checkout do código do PR; exigir aprovação para workflows de colaboradores externos; segredos não ficam disponíveis para forks |
| Logs públicos | Logs do Actions são visíveis a todos: nunca imprimir valores de configuração |
| E-mail nos commits | Usar o e-mail `noreply` do GitHub e ativar "Block command line pushes that expose my email" |
| Dados pessoais | Seeds, testes, prints e docs só com dados fictícios |
| Contribuições | Issues abertas, PRs de terceiros só com revisão; `SECURITY.md` aponta para o canal privado — ativar **Settings → Code security → Private vulnerability reporting** |

### Licença (D-36)
- Código sob **Apache License 2.0**: arquivo `LICENSE` com o texto oficial e `NOTICE` com o aviso de autoria.
- A própria Apache 2.0 (seção 6) não concede direito de uso de marcas. O `NOTICE` e o README reforçam:
  "O nome Escobar Cookies, o logo, o mascote e demais artes não estão incluídos nesta licença. Todos os direitos reservados."
- Cada pacote de terceiros mantém a própria licença (todas permissivas, RNF-06).

### Marca fora do repositório (D-35)
- As artes **não são versionadas**: `docs/identidade-visual/` fica só na máquina do dono (ignorada pelo `.gitignore`,
  exceto o README da pasta).
- Originais e backup: armazenamento pessoal do dono (ex.: Google Drive), privado.
- Versões usadas pelo site: bucket público `brand-assets` no Supabase Storage. Google Drive **não** é usado para servir
  imagens ao site (links instáveis, limites de acesso e bloqueios de hotlink).
- O front lê `VITE_BRAND_NAME` e `VITE_BRAND_ASSETS_URL` (ver doc 06). Quem clonar o repo recebe um app sem marca.
- Proteção do nome e do logo contra uso indevido: registro de marca no INPI (decisão do dono, fora do escopo técnico).

## Front-end — Netlify
| Configuração | Valor |
|---|---|
| Base directory | `src/front-end` |
| Build, publish, redirects e headers | Definidos em `src/front-end/netlify.toml` (app + Storybook, fallback de SPA, headers de segurança). O Netlify instala as dependências sozinho antes do build — confirmar no log do primeiro deploy |
| Versão do Node | **Node 26 LTS** (D-54), definida em `src/front-end/.nvmrc` — fonte única, lida pelo Netlify e pelo CI. Não criar a variável `NODE_VERSION` no Netlify: ela sobrescreveria o `.nvmrc`. Trocar de versão = mudar o `.nvmrc` e o major do `@types/node` juntos, só para versões LTS |
| Env vars | `VITE_API_URL`, `VITE_SUPABASE_URL`, `VITE_SUPABASE_PUBLISHABLE_KEY`, `VITE_BRAND_NAME`, `VITE_BRAND_ASSETS_URL`. O Vite grava os valores no build: depois de mudar uma variável, é preciso um novo deploy |

## Storybook — no mesmo site, em `/storybook/`
- O build do Netlify (`src/front-end/netlify.toml`) gera o app em `dist/` e o Storybook em `dist/storybook/`.
- Um único site, sem configuração extra; o catálogo fica em `https://<site>.netlify.app/storybook/`.
- As stories usam só dados fictícios e não chamam a API.

## Back-end — Render (Web Service, Docker)
| Configuração | Valor |
|---|---|
| Root directory | `src/back-end` |
| Dockerfile | `src/back-end/Dockerfile`, multi-stage: `sdk` para build e `aspnet` para runtime, com a versão exata fixada (ex.: `aspnet:10.0.16`, D-76), usuário não-root |
| Porta | O Render define `PORT`; `Program.cs` passa a escutar nela |
| Health check | `/api/health` |
| Env vars | ver tabela em 05 |

| Serviço | `escoseller` → `https://escoseller.onrender.com` |
| Região | **Ohio (US East)**, perto do banco no Canadá (D-53) |
| Plano | Free: 0,1 CPU, 512 MB RAM |

Free tier: dorme após ~15 min sem requisições (acordar leva dezenas de segundos) e não tem disco persistente —
nada deve ser gravado em disco local (arquivos vão para o Supabase Storage).

### Despertador (D-52)
- Um monitor externo gratuito (cron-job.org) chama `HEAD /api/health` **a cada 10 minutos**, então a API não dorme.
- Usar o método **HEAD**, não GET: ele não traz corpo, e o cron-job.org recusa respostas grandes — como a página
  HTML que o Render devolve enquanto o serviço está acordando ("response was larger than the allowed limit").
- Cabe na cota: o plano gratuito dá 750 h/mês por workspace, e um serviço ligado o mês todo usa ~730 h.
  **Só um serviço gratuito pode ficar sempre ligado**; um segundo estouraria a cota.
- É uma prática tolerada, não garantida: se o Render mudar a regra ou a cota, a alternativa é o Google Cloud Run
  (mesmo container, acorda em 1–3 s, exige cartão e alerta de orçamento).
- O front continua tratando o cold start ("Acordando o servidor…") para quando o despertador falhar.

## Banco e Auth — Supabase
- Projeto `EscoSeller`, região **Canada (Central) `ca-central-1`** (D-53): quem conversa com o banco é a API, e o
  Render gratuito não tem região na América do Sul; com a API no leste dos EUA, o banco fica a poucos milissegundos.
- **Conexão da API:** pela string do **pooler (Supavisor) em modo sessão**, que funciona em IPv4 (a conexão direta
  pode ser apenas IPv6), com o usuário próprio da API e TLS verificado (D-65). Passo a passo em "Fase 2" abaixo.
- Auth: confirmação de e-mail obrigatória (o cliente só é criado depois dela), só o provedor de e-mail e senha,
  **SMTP próprio** (Brevo, já configurado), política de senha, URL do site e templates em pt-BR — ver "Fase 2" abaixo.
- Storage: buckets `product-images` (público, Fase 3, passo a passo abaixo), `payment-receipts` (privado, Fase 6) e
  `brand-assets` (público, D-35).
- Atenção à pausa por inatividade do plano gratuito.

### Aplicar as migrations no Supabase (feito pelo dono)
A senha do banco **nunca** passa pelo git, pelo chat, por arquivo do projeto nem pelo histórico do terminal. Por isso o
caminho recomendado nem usa a senha: o `dotnet ef` gera um script SQL (só o schema, sem segredo) e o dono o executa no
SQL Editor do Supabase, onde já está logado (D-62).

**0. Antes da primeira aplicação, no painel do Supabase:**
- **Authentication → Sign In / Providers → Email:** "Confirm email" **ligado**. O cliente só é criado depois da
  confirmação (doc 04).
- **Nenhum outro provedor de login** (Google etc.) ligado: o sistema só usa e-mail e senha.
- **Data API desligada:** Integrations → **Data API** → *Overview* → desligar **Enable Data API**. Em *Settings*, na
  mesma tela, desligar também **Automatically expose new tables**. A API não usa a Data API; o RLS e as revogações
  das migrations são a segunda camada (doc 04). Auth e Storage são serviços separados e continuam funcionando.

**1. Gerar o script**, no PowerShell, dentro de `src/back-end` (não pede senha nem conecta no banco):
```powershell
dotnet tool restore
dotnet ef migrations script --idempotent --project EscoSeller.Infra.Data --startup-project EscoSeller.Infra.Data --output "$env:USERPROFILE\Downloads\escoseller-migrations.sql"
```
O arquivo fica **fora do repositório**. Com `--idempotent`, o script pula as migrations já aplicadas: o mesmo
comando serve para as próximas fases.

**2. Executar:** Supabase → **SQL Editor** → *New query* → colar o conteúdo do arquivo → **Run**. Cada migration roda
numa transação: se der erro, ela não fica pela metade. Se o Supabase recusar algo (por exemplo, o `create trigger` em
`auth.users`), pare e traga a mensagem para análise antes de tentar de novo.

**3. Conferir**, no SQL Editor:
- `src/back-end/database/check-consistency.sql` deve voltar **vazio**;
- a consulta abaixo deve voltar **vazia** (nenhuma permissão da Data API nas tabelas):
  ```sql
  select tablename, role_name
    from pg_tables
   cross join unnest(array['anon', 'authenticated', 'service_role']) as role_name
   where schemaname = 'public'
     and has_table_privilege(role_name, format('%I.%I', schemaname, tablename), 'select,insert,update,delete');
  ```
- `select tgname from pg_trigger where tgrelid = 'auth.users'::regclass and tgname like 'customers_%';` deve voltar
  os **2** triggers;
- a consulta abaixo deve voltar **vazia** (nenhuma tabela sem RLS). No **Table Editor**, nenhuma tabela pode aparecer
  com o aviso *Unrestricted*, que o Supabase mostra só nas tabelas **sem** RLS:
  ```sql
  select tablename from pg_tables where schemaname = 'public' and not rowsecurity;
  ```

**Alternativa pela linha de comando** (só se o SQL Editor não servir): usar o **Session pooler** (Connect → Session
pooler), com TLS verificado (`SSL Mode=VerifyFull` + certificado raiz baixado em Project Settings → Database → SSL
Configuration) e a senha lida sem eco, para não ir ao histórico:
```powershell
$password = Read-Host "Senha do banco" -AsSecureString
try {
    $plainPassword = [System.Net.NetworkCredential]::new("", $password).Password
    $env:ConnectionStrings__Default = "Host=<host do pooler>;Port=5432;Database=postgres;Username=postgres.<projeto>;Password='$plainPassword';SSL Mode=VerifyFull;Root Certificate=<caminho do certificado .crt>"
    dotnet ef database update --project EscoSeller.Infra.Data --startup-project EscoSeller.Infra.Data
}
finally {
    Remove-Item Env:ConnectionStrings__Default -ErrorAction SilentlyContinue
    $plainPassword = $null
}
```

- **Voltar atrás em produção:** não usar. O `Down` da `InitialSchema` apaga as tabelas **com os dados**; só com backup
  recente e script revisado (`dotnet ef migrations script <de> <para>`). O `Down` da `SupabaseIntegration` mantém RLS
  e revogações de propósito (doc 04).
- O `seed-development.sql` **não** é aplicado em produção.
- Antes de aplicar, rode os testes localmente (`dotnet test`, com o Docker Desktop aberto) ou confira o CI do PR.

### Fase 2: Auth, usuário da API e variáveis (feito pelo dono, depois do merge)
Nenhum destes passos coloca senha ou chave no git, no chat ou no terminal.

**1. Supabase Auth** (no painel, em *Authentication*):
- **URL Configuration:** *Site URL* = `https://escoseller.netlify.app`; em *Redirect URLs*, só
  `https://escoseller.netlify.app/**`. Os e-mails apontam para o *Site URL* (D-67). Para testar um link de e-mail no
  computador, troque o começo do endereço por `http://localhost:5173` antes de abrir.
- **Sign In / Providers → Email**
  (`https://supabase.com/dashboard/project/<projeto>/auth/providers?provider=Email`):
  - *Confirm email* ligado (já feito na Fase 1);
  - tamanho mínimo da senha **8** e exigência de **letras e números** (o front confere a mesma regra);
  - **Require current password when changing password** ligado: é o servidor que confere a senha atual na tela
    "Minha conta" (D-67). O link de recuperação de senha continua funcionando sem a senha atual;
  - a reautenticação por código ao trocar a senha fica **desligada**: o front não tem essa tela;
  - **Secure email change** fica **ligado** (é o padrão): o site não troca e-mail, mas o Supabase aceita o pedido de
    qualquer sessão aberta, e com essa opção os dois endereços precisam confirmar a troca.
- **Emails → Templates:** em *Confirm signup* e *Reset password*, colar o conteúdo de
  `docs/supabase/email-templates/` (assunto no comentário de cada arquivo; trocar `[NOME DA LOJA]` pelo nome da loja).
- **Rate Limits:** *Rate limit for sending emails* = **12** por hora. O plano gratuito do Brevo envia até 300 e-mails
  por dia (12 × 24 = 288), e o limite segura quem tentar gastar a cota com cadastros falsos.

**2. Aplicar a migration `ApiDatabaseRole`:** passos 1 e 2 de "Aplicar as migrations" acima (o script idempotente
pula o que já foi aplicado). Ela cria o usuário `escoseller_api` **sem login** e com os privilégios mínimos (doc 04).

**3. Definir a senha do usuário da API**, no SQL Editor. A função temporária gera a senha dentro do banco: ela não fica
no texto da consulta nem no log de comandos, e aparece uma única vez no resultado.

Antes, confira que o banco não grava os comandos de dentro das funções:
```sql
select name, setting from pg_settings where name in ('pgaudit.log', 'pg_stat_statements.track');
```
O esperado é `none` para `pgaudit.log` (ou a linha nem aparecer) e `top` para `pg_stat_statements.track`. Se vier outro
valor, pare e traga o resultado para análise: o `alter role` com a senha poderia ir para um log.

Depois, gere a senha:
```sql
create function pg_temp.set_api_password() returns text language plpgsql as $$
declare new_password text := replace(gen_random_uuid()::text || gen_random_uuid()::text, '-', '');
begin
  execute format('alter role escoseller_api with login password %L', new_password);
  return new_password;
end $$;
select pg_temp.set_api_password();
```
Copie o resultado direto para o passo 4. Rodar de novo gera outra senha (e a anterior deixa de valer): é assim que se
troca a senha se ela vazar.

**4. Render** → serviço `escoseller` → *Environment*:
- `ConnectionStrings__Default` =
  `Host=<host do Session pooler>;Port=5432;Database=postgres;Username=escoseller_api.<projeto>;Password=<senha do passo 3>;SSL Mode=VerifyFull;Maximum Pool Size=5`
  - o host está em *Connect → Session pooler*; `<projeto>` é o id do projeto (o mesmo da URL do painel);
  - o certificado raiz do Supabase já vai junto da API (`Certificates/`, válido até 26/04/2031), por isso não há
    `Root Certificate` na string;
  - `Maximum Pool Size=5` limita as conexões abertas pela API (o padrão do Npgsql, 100, passa do que o pooler do
    plano gratuito aceita).
- `Supabase__Url` = `https://<projeto>.supabase.co`.
- Salvar e esperar o deploy. Se a API não subir, o log do Render diz qual variável falta.

**5. Netlify** → *Site configuration → Environment variables*:
- `VITE_SUPABASE_URL` = `https://<projeto>.supabase.co`;
- `VITE_SUPABASE_PUBLISHABLE_KEY` = a chave *publishable* (*Project Settings → API Keys*). **Nunca** a *secret*;
- apagar `VITE_SUPABASE_ANON_KEY`, se existir, e disparar um novo deploy.

**6. Criar a conta do dono e marcá-la como dono.**
- Antes do cadastro, em *Authentication → Users*, procure o seu e-mail. Se aparecer um usuário **não confirmado** que
  você não criou, apague-o: alguém pode ter cadastrado o seu e-mail com uma senha dele (doc 07).
- O cadastro pelo site já é o teste do fluxo: "Criar conta" → o e-mail chega (olhar o spam) → "Confirmar meu e-mail"
  → o site pede o login (D-71) → entrar com a **sua** senha → área do cliente. Entrar com a senha que você escolheu é
  a prova de que a conta é sua.
- Depois, só no SQL Editor (o comando tem o seu e-mail, então nunca vai para arquivo do repositório):
  ```sql
  update store_settings set owner_user_id = (select id from auth.users where email = '<seu e-mail>');
  ```
- Não crie contas de teste em produção: cada conta confirmada vira um cliente, e apagar cliente só chega na Fase 6.
- **Fechar o cadastro (D-72):** com a sua conta criada e marcada como dono, desligar *Authentication → Sign In /
  Providers → Allow new users to sign up* e salvar. Fica fechado até a Fase 4, quando a vitrine abre. Login e
  recuperação de senha de quem já tem conta continuam funcionando.

**7. Conferir:**
- no SQL Editor, `select rolcanlogin, rolsuper, rolbypassrls from pg_roles where rolname = 'escoseller_api';` →
  `true`, `false`, `false`; e `select owner_user_id is not null from store_settings;` → `true`;
- o usuário da API não cria tabelas nem lê os logins; a consulta abaixo deve voltar `false` nas três colunas:
  ```sql
  select has_schema_privilege('escoseller_api', 'public', 'create'),
         has_schema_privilege('escoseller_api', 'auth', 'usage'),
         has_table_privilege('escoseller_api', 'auth.users', 'select');
  ```
- `https://escoseller.onrender.com/api/me/profile` sem login → **401**;
- "Criar conta" no site, com o **seu** e-mail (assim, se o cadastro ainda estiver aberto, nada é criado nem enviado a
  outra pessoa) → "O cadastro está fechado no momento." (D-72);
- no site, com a conta do dono: o cabeçalho mostra o seu nome; o atalho "Painel do dono" aparece; "Minha conta" salva
  nome e telefone; trocar a senha com a senha atual **errada** dá "A senha atual está incorreta."; sair → "Esqueci a
  senha" → e-mail → "Continuar" → o site mostra o seu e-mail → nova senha → o site pede o login → entrar com a senha
  nova.

### Fase 3: status de rascunho dos produtos (feito pelo dono, **antes** do merge)
A migration `DraftProductStatus` só acrescenta o `draft` à lista de status aceitos no banco. Nada muda para a versão que
está no ar, então ela pode ser aplicada com calma antes do merge. Ao contrário, sem ela, a API nova responde erro 500 ao
cadastrar um produto.

1. Com a branch do PR aberta no computador (a migration ainda não está na `main`), siga os passos 1 e 2 de "Aplicar as
   migrations no Supabase". O script pula sozinho as migrations já aplicadas.
2. Confira, no SQL Editor: a consulta abaixo deve mostrar `draft` na lista.
   ```sql
   select pg_get_constraintdef(oid) from pg_constraint where conname = 'ck_products_status';
   ```

### Fase 3: fotos dos produtos (feito pelo dono, **antes** do merge)
Na produção, a API nova não sobe sem a `Supabase__SecretKey`. Se ela faltar, o Render mantém a versão anterior no ar
e o log diz qual variável falta. A versão que está no ar ignora a variável, então os passos podem ser feitos com calma.

1. **Bucket**, no painel do Supabase: *Storage → New bucket*.
   - Nome `product-images`, com **Public bucket** ligado.
   - Nas opções do bucket, limite o tamanho dos arquivos a `1 MB` e os tipos aceitos (*MIME types*) a `image/webp`. A
     API sempre manda WebP de cerca de 100 kB; os limites barram qualquer outra coisa.
   - Não crie políticas (*policies*): a API grava com a *secret key*, e ninguém mais deve gravar.
2. **Chave da API**: em *Project Settings → API Keys*, na parte das *secret keys*, crie uma nova com o nome
   `escoseller_api`.
   - Copie a chave (`sb_secret_…`) direto para o passo 3, sem colar em chat, arquivo ou terminal.
   - Ela é só da API: se vazar, revogue só ela nessa mesma tela e crie outra (D-87).
3. **Render** → serviço `escoseller` → *Environment*: `Supabase__SecretKey` = a chave do passo 2. Salvar.
4. Fazer o merge do PR. Depois do deploy, envie uma foto num produto de teste e confira se ela aparece.

## E-mail — sem domínio próprio (D-21)
- Mesmo SMTP usado pelo Supabase Auth (confirmação/recuperação) e pela API (comprovantes, avisos RN-18, lote).
- **Sem domínio próprio, o Resend não serve:** o plano gratuito só envia para o e-mail do próprio dono enquanto
  não houver domínio verificado.
- **Recomendado: Brevo (plano gratuito)** com um **remetente verificado** (um e-mail criado para a loja). Funciona sem
  domínio, mas o risco de cair em spam é maior — por isso os textos de cadastro devem pedir para o cliente checar o spam.
- Confirmar limites atuais (envios por dia) e regras de remetente na página do Brevo antes de configurar.

## CI (GitHub Actions)
| Workflow | Gatilho | Passos |
|---|---|---|
| `backend-ci` | Todo PR · push na `main` que toca `src/back-end/**` | restore, build, testes (Testcontainers a partir da Fase 1) e `docker build` da imagem do Render |
| `frontend-ci` | Todo PR · push na `main` que toca `src/front-end/**` | `npm ci`, `npm run check` (lint, cores, tipos, testes), build do app e do Storybook |
| `secret-scan` | Todo PR · todo push na `main` | gitleaks CLI em todo o histórico do git |
| `db-backup` | agendado (semanal) | `pg_dump` do Supabase, **criptografado** (ex.: `age`) antes de sair do runner, enviado a um destino privado (repositório privado separado ou armazenamento do dono). **Nunca** como artefato deste repo: artefatos de repo público podem ser baixados por terceiros |

- **Nos PRs os três workflows sempre rodam** (sem filtro de caminho): um check obrigatório que é pulado fica
  "pendente" para sempre e travaria PRs que só mexem em docs. Os três podem ser marcados como obrigatórios na `main`.
- **Dependabot** ignora atualizações *major* de pacotes e imagens do .NET (o projeto fica no .NET 10 LTS, D-02).
  Se mesmo assim aparecer um PR de major, confira o nome da dependência no título e ajuste o `ignore`.
- **Atualizações do .NET (D-75, D-76):** a cada correção do .NET (em geral uma vez por mês), o Dependabot abre até dois
  PRs: um com os pacotes `Microsoft.*` do grupo `dotnet` e outro com as imagens `sdk` e `aspnet` do `Dockerfile`.
  Revisar, esperar o CI e fazer o merge dos dois: o merge da imagem é o que leva o runtime corrigido para o Render.
  No PR dos pacotes, conferir:
  - se os fixados como dependência indireta (`Microsoft.EntityFrameworkCore.Relational`, `Microsoft.Bcl.Cryptography`)
    subiram junto. Ainda não se sabe se o Dependabot os atualiza; se um ficar para trás (o CI falha com NU1109 ou
    CS1705), subir à mão no mesmo PR, na versão do EF Core;
  - se o `dotnet-ef` (`dotnet-tools.json`) subiu junto com o EF Core; se não, subir à mão no mesmo PR.

  Um alerta de segurança pode chegar num PR à parte, só com o pacote afetado.
- **Alertas de segurança:** o GitHub avisa das falhas conhecidas nas dependências (aba *Security → Dependabot*), e o
  audit do NuGet barra o `dotnet restore` do CI quando um pacote tem vulnerabilidade (D-73). Para receber os alertas
  por e-mail: GitHub → *Settings → Notifications → Dependabot alerts*.
- **gitleaks:** versão e SHA-256 ficam fixos em `secret-scan.yml`. O Dependabot não os atualiza: para subir de versão,
  troque os dois juntos, copiando o hash do arquivo de checksums do release oficial.

## Ambientes
| Ambiente | Front | API | Banco |
|---|---|---|---|
| Local | `npm run dev` (5173) · Storybook `npm run storybook` (6006) | `dotnet run --project EscoSeller.WebApi` (5080) | Supabase local (CLI) ou projeto de dev |
| Produção | Netlify | Render | Projeto Supabase de produção |

## Domínio próprio — não usar por enquanto (D-21)
- O app usa os subdomínios gratuitos (`*.netlify.app`, `*.onrender.com`).
- Isso funciona porque a sessão do Supabase fica no navegador e a API recebe o token no header `Authorization`
  (não depende de cookies entre sites).
- Reavaliar no futuro se a entrega de e-mails virar problema; um domínio resolve isso e permite `app.` / `api.`.
