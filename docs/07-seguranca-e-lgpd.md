# 07 — Segurança e LGPD

## Autenticação
- Supabase Auth com e-mail + senha e confirmação de e-mail obrigatória (SMTP próprio configurado). Nenhum outro
  provedor de login. A confirmação **precisa** ficar ligada: o cliente só é criado depois dela (doc 04).
- Access token curto (padrão do Supabase, ~1 h, pode ser reduzido) + refresh token com rotação gerenciados pelo
  `@supabase/auth-js` (D-66). A sessão fica no `localStorage` do navegador (padrão do Supabase): por isso a CSP
  (Fase 11) e o tratamento de texto digitado como texto, nunca HTML, importam.
- A API valida **cada** requisição (assinatura, emissor, audiência, expiração) com as **chaves públicas** do projeto
  (JWKS): só aceita ES256/RS256, então um token assinado com o segredo antigo (HS256) é recusado. Tolerância de
  relógio de 30 s; login anônimo do Supabase recusado (D-66). Nenhum segredo fica no front: ele só tem a chave
  *publishable*.
- **Senha:** mínimo de 8 caracteres, com letras e números (configurado no Supabase Auth e conferido no formulário).
  Trocar a senha pede a senha atual, conferida pelo servidor do Supabase. *Secure email change* fica ligado (doc 08):
  o site não troca e-mail, mas uma sessão aberta poderia pedir a troca direto ao Supabase.
- **Links dos e-mails (D-67):** confirmação e recuperação usam `token_hash` e só são consumidos quando a pessoa toca no
  botão da tela, para que antivírus de e-mail não gastem o link de uso único. Os templates (pt-BR) ficam em
  `docs/supabase/email-templates/`.
- **Links nunca deixam a pessoa logada (D-71):**
  - *Confirmação:* o link só prova que o e-mail é de quem o abriu. Depois dele o site pede o login com a senha, porque
    quem cadastra o e-mail de outra pessoa escolhe a senha. A pessoa dona do e-mail, sem essa senha, usa "Esqueci a
    senha" e a conta passa a ser só dela. O Supabase também não troca a senha de um cadastro não confirmado quando alguém se
    cadastra de novo com o mesmo e-mail; o dono confere a própria conta antes de se cadastrar (doc 08, passo 6).
  - *Recuperação:* a tela mostra o e-mail da conta que o link abriu, para quem recebeu de propósito um link de outra
    conta perceber. Depois de salvar, **todas** as sessões da conta são encerradas e o site pede o login com a senha
    nova: quem conhecia a senha antiga perde o acesso. A sessão aberta pelo link troca a senha sem pedir a atual (o
    Supabase dispensa nesse caso), o que é aceitável porque o fluxo termina no logout.
- O cabeçalho da área do cliente mostra o nome da conta aberta, para ninguém continuar na conta de outra pessoa sem
  perceber. "Sair" apaga a sessão do navegador mesmo sem internet.
- **Quem é cliente não aparece nas telas (risco aceito):** o cadastro (com a confirmação ligada) e a recuperação de
  senha respondem igual para e-mails com e sem conta. O Supabase limita o envio de e-mails só para endereços que têm
  conta, e a tela de recuperação mostra esse limite como "enviamos o link". Quem chamar a API do Supabase direto ainda
  consegue descobrir pelo código de erro; o ganho (saber que alguém compra cookies) é pequeno e as tentativas são
  limitadas.
- **Abuso de cadastro e de e-mails:** limite de 12 e-mails por hora no Supabase Auth (doc 08) e cadastro fechado até a
  Fase 4 (D-72). CAPTCHA no cadastro e na recuperação entra na Fase 4, quando o cadastro abrir de
  vez.

## Autorização
- Admin = usuário cujo id está em `store_settings.owner_user_id`. Só existe um; definir esse campo é feito
  **manualmente via SQL**, nunca por endpoint — o usuário da API nem tem permissão de alterar essa coluna (D-65).
- Quem é dono ou cliente é lido **do banco a cada requisição**, não de claims no token (D-69): trocar o dono ou
  anonimizar um cliente vale na hora, sem esperar o token expirar.
- A API é **fechada por padrão**: toda rota exige login, exceto as marcadas como públicas (hoje só `/api/health`).
- **Nenhuma ligação automática** entre conta e pré-cadastro (D-63): o telefone do cadastro não é verificado, então
  o dono valida cada ligação (RN-22). Enquanto isso, a conta com telefone igual ao de um pré-cadastro não faz pedidos,
  e ninguém herda o histórico ou o fiado de outra pessoa. Vale também para quem troca o telefone em "Minha conta" para
  o de um pré-cadastro: a conta volta a aguardar a revisão.
- Endpoints `/api/me/*` sempre filtram por `sub` do token. Teste obrigatório: cliente A não lê nem altera dados do cliente B (IDOR).
- Endpoints `/api/admin/*` exigem `AdminOnly`, e os `/api/me/*`, `CustomerOnly`. Um teste percorre todas as rotas registradas
  e falha se alguma esquecer a política da sua área (`AccessPolicyTests`).
- Data API do Supabase fechada em três camadas: desligada no painel, RLS ativo sem políticas para os papéis dela em
  `public` e privilégios de `anon`, `authenticated` e `service_role` revogados (doc 04, doc 08).
- **Usuário próprio da API no banco (`escoseller_api`, D-65):** sem superusuário nem `bypassrls`; as políticas de RLS
  existem só para ele; não lê o schema `auth`, não cria tabelas, não executa as funções internas dos triggers e não
  mexe no histórico de migrations. Um erro ou injeção na API fica preso a esses limites.

## Entradas e arquivos
- Validação de todas as entradas na Application (FluentValidation); consultas parametrizadas (EF Core).
- Nome e telefone do cadastro chegam pelos metadados do Supabase, digitados pela pessoa: o trigger limpa e limita
  (doc 04), e telas, PDFs, e-mails e exportações sempre os tratam como texto (sem HTML; em CSV, sem permitir fórmula).
- Uploads: checar tipo real (magic bytes) e tamanho (imagens de produto ≤ 5 MB; comprovantes ≤ 5 MB, `jpg/png/webp/pdf`).
- Imagens de produto: a API abre o arquivo com o SkiaSharp e só aceita o que ele reconhece como JPEG, PNG ou WebP (a
  extensão e o tipo enviados não contam). Antes de abrir, a API confere o tamanho que o arquivo declara e recusa JPEG
  acima de 50 megapixels e PNG ou WebP acima de 25, e converte uma foto por vez: um arquivo pequeno que declara uma
  imagem enorme esgotaria a memória da instância gratuita. A foto é redesenhada em WebP, o que descarta os metadados/EXIF, inclusive a
  localização (D-85). O nome no bucket é aleatório (D-87).
- Corpo das requisições: o servidor recusa acima de 64 kB antes de ler (todo JSON da API é pequeno); só o envio de foto
  aceita até 6 MB, e a própria API explica o limite de 5 MB (D-87).
- Comprovantes em bucket privado; acesso apenas por URL assinada de curta duração gerada para o admin.

## Proteções de API
- HTTPS (Netlify/Render já fornecem). CORS restrito ao domínio do front (lembrando: CORS não é autenticação).
- Rate limiting (ASP.NET Core `RateLimiter`) em envio de comprovante e mensagens em lote; o rate limit de login fica no Supabase.
- Cabeçalhos de segurança no Netlify (`src/front-end/netlify.toml`): `X-Content-Type-Options`, `Referrer-Policy`,
  `X-Frame-Options`, `Permissions-Policy` já configurados; **CSP** entra na Fase 11, quando as origens (API, Supabase,
  bucket da marca) estiverem definidas.
- **Storybook na mesma origem (decidir na Fase 11):** em `/storybook/` (D-45), um script do catálogo roda no mesmo
  endereço do site e alcançaria a sessão guardada no `localStorage`. Junto com a CSP, decidir entre publicá-lo em
  outro endereço ou manter, com o catálogo sem dependências de terceiros carregadas em tempo de execução.
- Logs sem dados pessoais nem tokens.

## Segredos
- Somente em variáveis de ambiente (Render, Netlify). `.env` no `.gitignore`; versionar apenas `.env.example`.
- *Secret key* da API (`Supabase__SecretKey`) e senha do banco **só** no back-end. A *secret key* é só da API: se vazar,
  revogue-a no painel (*Settings → API Keys*) sem mexer nas outras (D-87). Vazar essa chave é incidente de LGPD: ela
  lista os logins (e-mail, nome e telefone) pela administração do Auth e abre todos os buckets, inclusive os
  comprovantes a partir da Fase 6.
- A senha do banco nunca é digitada em linha de comando nem colada no chat: as migrations são aplicadas pelo SQL Editor
  do Supabase (doc 08). A senha do usuário da API é gerada pelo dono no próprio SQL Editor e vai direto para o Render.
- A API conecta com TLS verificado (`SSL Mode=VerifyFull`), usando o certificado raiz do Supabase que vai junto da
  imagem (é público). Em produção, a API não sobe sem `VerifyFull`.
- **O repositório é público** (D-28): todo o código, docs, histórico do git e logs do CI são visíveis. As proteções
  obrigatórias estão em `docs/08-infra-e-deploy.md` → "Segurança de repositório público".
- A chave Pix, o WhatsApp e o e-mail de notificação ficam em `store_settings` no banco, nunca em código ou config versionada.

## Sites falsos (phishing)
Copiar a aparência de qualquer site é trivial, com ou sem código aberto. As defesas são:
- **Aviso fixo no Pix** para conferir o nome do recebedor no app do banco (RN-14, D-34) — a principal.
- **Endereço oficial divulgado só por canais do dono:** QR dos cartões, bio do Instagram, WhatsApp.
- **CORS e URLs de redirecionamento do Supabase Auth** restritos ao domínio oficial: um site falso não usa a API nem o login reais.
- **Marca fora do repositório** (D-35): quem clona não recebe um "fake pronto".
- **Denúncia de abuso** em Netlify, Render e GitHub; registro de marca no INPI agiliza remoções.

## LGPD
| Dado | Finalidade | Base |
|---|---|---|
| Nome, e-mail, telefone | Identificar o cliente, contato sobre pedidos e cobrança | Execução de contrato |
| Pedidos, pagamentos, créditos | Controle de vendas e saldo | Execução de contrato / obrigação legal |
| Comprovantes Pix | Conferência de pagamento | Execução de contrato |

- Coletar só o necessário (sem CPF, sem endereço).
- O formulário de cadastro diz em uma linha para que servem nome, telefone e e-mail. A página curta de **política de
  privacidade** e o aceite no cadastro chegam na Fase 11 (D-68).
- **Pedido de exclusão antes da Fase 6** (ainda sem tela): o dono atende à mão, na ordem da RN-19. (1) Confira que o
  saldo não é negativo. (2) No SQL Editor, anonimize o cliente (e, quando existirem, as observações dos pedidos,
  pagamentos, créditos e comprovantes dele):
  ```sql
  update customers
     set full_name = 'Cliente removido', email = null, phone = null, anonymized_at = now(), updated_at = now()
   where auth_user_id = (select id from auth.users where email = '<e-mail do cliente>');
  ```
  As observações das correções de estoque não são ligadas a ninguém (RN-23). A tela pede para não escrever nomes,
  mas confira: se o nome da pessoa aparecer, troque por "cliente removido".
  ```sql
  select id, notes from stock_movements where notes ilike '%<nome do cliente>%';
  update stock_movements set notes = replace(notes, '<nome como aparece>', 'cliente removido') where id = '<id encontrado>';
  ```
  (3) Só depois apague o login em *Authentication → Users*. O e-mail e o nome do cliente ficam só no SQL Editor,
  nunca em arquivo do repositório.
- **Exclusão de conta (RN-19, Fase 6, D-68):** bloqueada enquanto o cliente estiver devendo (saldo negativo). Com saldo zero ou
  positivo, dados pessoais são apagados/anonimizados e o histórico financeiro fica anônimo. A anonimização (inclusive
  observações livres e arquivos de comprovante) vem **antes** da exclusão do login.
- Mensagens em lote só para clientes com telefone/e-mail cadastrados; incluir forma de opt-out no futuro.

## Backups
- O plano gratuito do Supabase não faz backup automático: agendar `pg_dump` periódico (ex.: GitHub Actions
  semanal guardando em local privado) — ver 08.
