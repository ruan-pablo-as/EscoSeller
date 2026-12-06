# 07 — Segurança e LGPD

## Autenticação
- Supabase Auth com e-mail + senha e confirmação de e-mail obrigatória (SMTP próprio configurado). Nenhum outro
  provedor de login. A confirmação **precisa** ficar ligada: o cliente só é criado depois dela (doc 04).
- Access token curto (padrão do Supabase, ~1 h, pode ser reduzido) + refresh token com rotação gerenciados pelo `supabase-js`.
- A API valida **cada** requisição (assinatura, emissor, audiência, expiração). Nenhum segredo fica no front.

## Autorização
- Admin = usuário cujo id está em `store_settings.owner_user_id`. Só existe um; definir esse campo é feito
  **manualmente via SQL**, nunca por endpoint.
- **Nenhuma ligação automática** entre conta e pré-cadastro (D-63): o telefone do cadastro não é verificado, então
  o dono valida cada ligação (RN-22). Enquanto isso, a conta com telefone igual ao de um pré-cadastro não faz pedidos,
  e ninguém herda o histórico ou o fiado de outra pessoa.
- Endpoints `/api/me/*` sempre filtram por `sub` do token. Teste obrigatório: cliente A não lê nem altera dados do cliente B (IDOR).
- Endpoints `/api/admin/*` exigem `AdminOnly`.
- Data API do Supabase fechada em três camadas: desligada no painel, RLS ativo sem políticas em `public` e
  privilégios de `anon`, `authenticated` e `service_role` revogados (doc 04, doc 08).

## Entradas e arquivos
- Validação de todas as entradas na Application (FluentValidation); consultas parametrizadas (EF Core).
- Nome e telefone do cadastro chegam pelos metadados do Supabase, digitados pela pessoa: o trigger limpa e limita
  (doc 04), e telas, PDFs, e-mails e exportações sempre os tratam como texto (sem HTML; em CSV, sem permitir fórmula).
- Uploads: checar tipo real (magic bytes) e tamanho (imagens de produto ≤ 5 MB; comprovantes ≤ 5 MB, `jpg/png/webp/pdf`).
- Imagens de produto são re-encodadas (remove metadados/EXIF).
- Comprovantes em bucket privado; acesso apenas por URL assinada de curta duração gerada para o admin.

## Proteções de API
- HTTPS (Netlify/Render já fornecem). CORS restrito ao domínio do front (lembrando: CORS não é autenticação).
- Rate limiting (ASP.NET Core `RateLimiter`) em envio de comprovante e mensagens em lote; o rate limit de login fica no Supabase.
- Cabeçalhos de segurança no Netlify (`src/front-end/netlify.toml`): `X-Content-Type-Options`, `Referrer-Policy`,
  `X-Frame-Options`, `Permissions-Policy` já configurados; **CSP** entra na Fase 11, quando as origens (API, Supabase,
  bucket da marca) estiverem definidas.
- Logs sem dados pessoais nem tokens.

## Segredos
- Somente em variáveis de ambiente (Render, Netlify). `.env` no `.gitignore`; versionar apenas `.env.example`.
- `service_role` do Supabase e senha do banco **só** no back-end.
- A senha do banco nunca é digitada em linha de comando nem colada no chat: as migrations são aplicadas pelo SQL Editor
  do Supabase (doc 08). A API conecta com TLS verificado (`SSL Mode=VerifyFull`).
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
- Página curta de **política de privacidade** e aceite no cadastro.
- **Exclusão de conta (RN-19):** bloqueada enquanto o cliente estiver devendo (saldo negativo). Com saldo zero ou
  positivo, dados pessoais são apagados/anonimizados e o histórico financeiro fica anônimo. A anonimização (inclusive
  observações livres e arquivos de comprovante) vem **antes** da exclusão do login.
- Mensagens em lote só para clientes com telefone/e-mail cadastrados; incluir forma de opt-out no futuro.

## Backups
- O plano gratuito do Supabase não faz backup automático: agendar `pg_dump` periódico (ex.: GitHub Actions
  semanal guardando em local privado) — ver 08.
