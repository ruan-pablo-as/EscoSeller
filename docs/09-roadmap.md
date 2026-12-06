# 09 — Roadmap de desenvolvimento

Cada fase termina com algo utilizável e testado. Agentes indicados entre parênteses.
"Pronto" = critérios atendidos + testes passando + docs atualizados.

## Fase 0 — Fundação (`devops`, `backend-dotnet`, `frontend-react`)
> **Concluída em 2026-12-01.** Front em `https://escoseller.netlify.app` (Storybook em `/storybook/`), API em
> `https://escoseller.onrender.com` com despertador, artes no bucket `brand-assets`, tela inicial com a marca e
> "API online". Pendente: tornar o repositório público e ativar as proteções do GitHub (só existem em repo público).

- Repositório git + GitHub **público**, `.gitignore` (já criado, exclui as artes da marca), `.editorconfig`,
  README bilíngue (`README.md` em inglês + `README.pt-BR.md`, D-37),
  `LICENSE` (Apache 2.0) + `NOTICE` com a exclusão da marca, SECURITY.md.
- Bucket `brand-assets` no Supabase com as artes enviadas pelo dono; `lib/brand.ts` + logo genérico de exemplo no front.
- Antes do primeiro commit: conferir com `git status` que nenhuma imagem de `docs/identidade-visual/` entrou.
- Proteções do repo público (docs/08): secret scanning + push protection, gitleaks, CodeQL, Dependabot, `main` protegida.
- Front React + Vite + TS: `tokens.css` com as camadas de tokens, lint que proíbe cores soltas e a estrutura de pastas
  de peças (06). Base React Aria Components + Tailwind (D-32), com as primeiras peças `ui` (Button, Card, Badge,
  TextField) e suas stories no Storybook (D-33), publicado em `/storybook/`.
- Solution `EscoSeller` com os 6 projetos + 3 de teste, referências conforme 05; `/api/health`, CORS e Dockerfile.
- Padrões de código (docs/12) e agente `code-reviewer`.
- Projeto Supabase, SMTP, buckets; Netlify e Render conectados (deploy de "hello world" + `/api/health`).
- CI dos dois lados + varredura de segredos.
**Pronto quando:** push na `main` publica front e API; o front exibe o status da API.

## Fase 1 — Modelo de dados (`database-architect`)
> Em andamento (branch `feat/fase-1-modelo-de-dados`): entidades, mapeamentos, migrations `InitialSchema` e
> `SupabaseIntegration`, scripts de seed e de conferência e testes de banco com Testcontainers — todos passando,
> com revisão de código e de segurança feitas; ligação com o pré-cadastro sempre pelo dono (D-63). Falta aplicar as
> migrations no Supabase (doc 08).

- Migrations EF + SQL do modelo v2 (doc 04): FK `auth.users`, triggers de criação de cliente, RLS e Data API
  fechada. (Os buckets do Storage são criados pelo painel.)
- Seed de desenvolvimento (produtos fictícios).
**Pronto quando:** o script das migrations cria tudo do zero; triggers de cliente funcionam em teste; a consulta
de conferência de saldo e estoque bate com os dados de seed.

## Fase 2 — Autenticação e conta (`frontend-react`, `backend-dotnet`, `security-reviewer`)
- CLI-01, CLI-02: cadastro, confirmação, login, recuperação, edição de perfil.
- Validação JWT na API, políticas `AdminOnly`/`CustomerOnly`.
- API conectando ao banco com usuário próprio e `SSL Mode=VerifyFull` (doc 11, notas).
**Pronto quando:** usuário se cadastra, confirma e-mail, loga; API recusa token inválido; revisão de segurança ok.

## Fase 3 — Catálogo do admin (`backend-dotnet`, `frontend-react`)
- ADM-01..05: produtos, imagens, status, estoque, remoção.
**Pronto quando:** admin gerencia produtos e o status reflete corretamente na vitrine (RN-01..03).

## Fase 4 — Vitrine e carrinho (`frontend-react`, `backend-dotnet`)
- CLI-07..11, CLI-17, ADM-20: vitrine, carrinho com data por item, observação, confirmação (RN-06, RN-07),
  aviso de dia restrito/sob encomenda e e-mail ao dono (RN-18).
- Proteção contra pedidos falsos esgotando o estoque (doc 11, notas).
**Pronto quando:** pedido confirmado baixa estoque e soma no saldo; não é possível comprar além do estoque (teste de concorrência).

## Fase 5 — Ciclo do pedido (`backend-dotnet`, `frontend-react`, `qa-tester`)
- CLI-12..14, ADM-09..11: edição, cancelamento, pedido lançado pelo admin, aprovação do cliente (RN-05, RN-08, RN-09).

## Fase 6 — Financeiro (`backend-dotnet`, `frontend-react`, `security-reviewer`)
- ADM-12..16, ADM-21, ADM-22, CLI-03..06: pagamentos e créditos (lançar, editar, excluir), clientes sem conta e
  ligação manual, fidelidade, configurações da loja, Pix BR Code com valor,
  envio de comprovante + e-mail ao dono (RN-10..14).

## Fase 7 — PDF de pendências (`backend-dotnet`)
- RN-17 com PDFsharp-MigraDoc em `Infra.Artifacts`.

## Fase 8 — Calendário (`backend-dotnet`, `frontend-react`)
- ADM-18, RN-16.

## Fase 9 — Métricas (`backend-dotnet`, `frontend-react`)
- ADM-17, RN-15; CLI-15 (painel pessoal do cliente) se houver tempo.

## Fase 10 — Contatos e mensagens (`backend-dotnet`, `frontend-react`)
- ADM-06..08: lista de clientes, links `wa.me` em lote, e-mail em lote.

## Fase 11 — Produção (`devops`, `security-reviewer`, `qa-tester`)
- Revisão de segurança completa, política de privacidade, backup agendado, monitoramento básico, dados reais.

## Backlog
- ADM-19 Promoções · CLI-16 Favoritos · WhatsApp API oficial · domínio próprio · PWA (ícone na tela inicial) ·
  lembrete de pedidos confirmados e não pagos há muito tempo (P-05).
