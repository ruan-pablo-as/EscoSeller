# 11 — Decisões e pendências

## Decisões (ADR resumido)

| # | Data | Decisão | Motivo |
|---|---|---|---|
| D-01 | 2026-11-20 | Front no Netlify, API no Render, banco/Auth/Storage no Supabase | Custo zero e peças trocáveis |
| D-02 | 2026-11-21 | Back-end em ASP.NET Core (.NET 10 LTS) com EF Core + Npgsql, camadas `EscoSeller.*` | Stack do dono |
| D-03 | 2026-11-21 | Front em React + Vite + TypeScript | Simples, popular, roda estático no Netlify |
| D-04 | 2026-11-21 | Supabase Auth para login; API valida JWT; front não acessa o banco | Segurança sem implementar auth do zero |
| D-05 | 2026-11-21 | RLS ativo sem políticas; autorização na API | Fecha a Data API pública |
| D-06 | 2026-11-21 | Pedido do cliente entra direto no saldo; aprovação só para pedidos lançados pelo admin | Definido pelo usuário |
| D-07 | 2026-11-21 | Pix por chave fixa, sem gateway; pagamentos lançados manualmente; comprovante opcional enviado ao e-mail do dono | Gateways cobram por transação |
| D-08 | 2026-11-21 | Sem entrega/retirada: só data de recebimento por item + observação | Venda presencial no trabalho |
| D-09 | 2026-11-21 | Estoque manual por produto, baixado na confirmação do pedido | Produção semanal |
| D-10 | 2026-11-21 | Edição/cancelamento livres até o pedido estar quitado integralmente | Definido pelo usuário |
| D-11 | 2026-11-21 | Créditos lançados pelo admin; fidelidade = crédito no valor do produto escolhido | Cartão fidelidade continua físico |
| D-12 | 2026-11-21 | Mensagens em lote via links `wa.me` (WhatsApp) e SMTP (e-mail) | Sem custo; API oficial no futuro |
| D-13 | 2026-11-21 | Um único admin, promovido via SQL | Definido pelo usuário |
| D-14 | 2026-11-21 | Promoções fora do escopo por ora | Definido pelo usuário |
| D-15 | 2026-11-21 | ~~Pagamentos e créditos alocados FIFO aos pedidos; saldo sempre derivado~~ — substituída por D-39 e D-40 | — |
| D-16 | 2026-11-21 | PDF: resumo + tabela "a pagar" + pagamentos/créditos recentes + Pix com valor | Legibilidade (usuário delegou a decisão) |
| D-17 | 2026-11-21 | Documentação em `docs/` como fonte única; agentes apontam para ela | Evita duplicação entre agentes |
| D-18 | 2026-11-22 | Três status de produto: `active`, `inactive` (visível, "Sem previsão de retorno", pausa temporária), `discontinued` (oculto, não volta). Remoção de produto já vendido = `discontinued` | P-01 respondida |
| D-19 | 2026-11-22 | Pedido do admin não pago reserva o estoque na criação e devolve na recusa/cancelamento | P-02 respondida |
| D-20 | 2026-11-22 | Dias restritos (padrão seg, sáb, dom) e produtos sob encomenda geram aviso para o cliente contatar o dono e e-mail ao dono; o pedido não é bloqueado | P-03 respondida |
| D-21 | 2026-11-22 | Sem domínio próprio; e-mail via Brevo com remetente verificado | Custo zero; Resend exige domínio para enviar a terceiros |
| D-22 | 2026-11-22 | Só bibliotecas 100% gratuitas e permissivas: SkiaSharp, Shouldly, PDFsharp-MigraDoc, etc. | Preferência do dono (RNF-06) |
| D-23 | 2026-11-22 | Saldo pelo ponto de vista do cliente: negativo = deve, zero = em dia, positivo = crédito | Pedido do dono; leitura igual a extrato bancário |
| D-24 | 2026-11-22 | Cliente devendo não exclui a própria conta | P-04 respondida (RN-19) |
| D-25 | 2026-11-22 | Código de produto `EC001` sequencial automático | P-06 respondida (RN-20) |
| D-26 | 2026-11-22 | Sem marcação de "entregue" no MVP | P-07 respondida |
| D-27 | 2026-11-22 | Rótulo de produto `inactive` para o cliente: "Sem previsão de retorno" | P-09 respondida |
| D-28 | 2026-11-22 | Repositório público no GitHub, com secret scanning, push protection, gitleaks, CodeQL, Dependabot e `main` protegida | Portfólio/modelo para outros devs sem perder segurança |
| D-29 | 2026-11-22 | Front em peças: camadas `styles → components/ui → features → pages`, páginas só montam peças | Evolução rápida e manutenção fácil ("Tetris") |
| D-30 | 2026-11-22 | Cores só via design tokens (marca → semânticos), nunca hex em componentes; lint no CI | Reuso e troca de tema em um lugar só |
| D-31 | 2026-11-22 | Biblioteca de componentes e ferramentas de catálogo só entram com aprovação do dono | Pedido do dono |
| D-32 | 2026-11-22 | Base de componentes: React Aria Components + Tailwind com tokens próprios, envolvidos em `components/ui` | Aprovado pelo dono (P-10); evita o visual genérico do shadcn/ui e traz DatePicker/Calendar acessíveis em pt-BR |
| D-33 | 2026-11-22 | Storybook como catálogo visual das peças, com addon de acessibilidade e publicação estática | Aprovado pelo dono (P-11); facilita reuso e vira vitrine do portfólio |
| D-34 | 2026-11-22 | Aviso fixo no Pix (tela e PDF) para conferir o nome do titular no app do banco; campo `pix_holder_name` | Principal defesa contra sites falsos |
| D-35 | 2026-11-22 | Repo público **sem a marca**: artes fora do git (originais no storage pessoal do dono, versões do site no bucket `brand-assets` do Supabase); nome e imagens por variáveis de ambiente | Quem clona não recebe um "fake pronto"; Google Drive descartado para servir imagens |
| D-36 | 2026-11-22 | Código sob Apache License 2.0, marca expressamente excluída no `NOTICE` e README | Permissiva para o portfólio e com cláusula explícita de que não cede uso de marcas |
| D-37 | 2026-11-22 | README bilíngue: `README.md` em inglês (padrão do GitHub) com link para `README.pt-BR.md`; docs internos e interface seguem em pt-BR | Alcance do portfólio |
| D-38 | 2026-11-22 | `customers` com id próprio e `auth_user_id` opcional (substitui `profiles`); cliente sem conta permitido; `email` em `customers`, sincronizado com o login; ligação automática só por e-mail confirmado | Preserva histórico ao excluir conta (RN-19) e permite cliente de corredor (RN-22) |
| D-39 | 2026-11-22 | Padrão "saldo + extrato": `customers.balance` gravado, explicado por pedidos, pagamentos e créditos; atualizado na mesma transação | Proposta do dono: leitura simples, sem overengineering |
| D-40 | 2026-11-22 | Situação de pagamento por pedido calculada no Domain (mais antigo → mais novo); removidas `order_settlements`, `order_status_history` e o crédito `refund` | Modelo conciso; cancelamento devolve o valor ao saldo sozinho |
| D-41 | 2026-11-22 | Pagamentos e créditos lançados errado são editados ou excluídos (sem anulação/`voided_at`) | Preferência do dono |
| D-42 | 2026-11-22 | `stock_movements` como extrato do estoque (`quantity_change` + motivo); arquivo de comprovante apagado 90 dias após análise; capa da imagem = `sort_order 0` | Rastreabilidade do estoque; economia do Storage e LGPD |
| D-43 | 2026-11-22 | Admin identificado por `store_settings.owner_user_id` (sem coluna `role`) | Só existe um admin |
| D-44 | 2026-11-29 | Fontes servidas pelo próprio site via Fontsource (OFL), sem Google Fonts | Privacidade/LGPD e funciona offline |
| D-45 | 2026-11-29 | Storybook publicado em `/storybook/` no mesmo site do Netlify; extras do instalador (Chromatic, MCP, testes no navegador) removidos | Um site só; nenhuma dependência sem aprovação |
| D-46 | 2026-11-30 | Padrões de código e legibilidade em `docs/12` (RNF-08) e agente `code-reviewer` revisando toda entrega | Pedido do dono: código compreensível por júnior+ sem depender de comentários |
| D-47 | 2026-11-30 | Varredura de segredos com o **gitleaks CLI** (MIT), não com o `gitleaks-action` (licença proprietária desde a v2) | RNF-06 vale também para ferramentas de CI |
| D-48 | 2026-11-30 | Back-end com xUnit v3 no Microsoft.Testing.Platform (`global.json`), avisos do compilador como erro, versões de pacotes centralizadas e testes de dependência entre camadas | Base moderna e rigorosa desde o início; a regra de camadas vira teste |
| D-49 | 2026-12-01 | Nos PRs, os workflows de CI rodam sempre (sem filtro de caminho); o `backend-ci` também faz `docker build`; o Dependabot ignora majors do .NET | Checks obrigatórios sem travar PRs de docs; a imagem do Render é testada antes do merge; o projeto fica no .NET 10 LTS |
| D-50 | 2026-12-01 | `Program.cs` só com o que é usado: controllers, autenticação/autorização e OpenAPI entram com os primeiros endpoints (Fase 2) | Sem configuração sem efeito (docs/12, princípios 4 e 6) |
| D-51 | 2026-12-01 | Mensagens de commit em português, separadas por contexto, com prefixo convencional (`feat`, `fix`, `docs`, `chore`, `ci`, `test`) | Pedido do dono |
| D-52 | 2026-12-01 | Render gratuito com "despertador": monitor externo chama `/api/health` a cada 10 min para a API não dormir | Evita esperas de dezenas de segundos sem custo nem cartão; Cloud Run fica como plano B |
| D-53 | 2026-12-01 | Supabase em Canada (Central) e API no Render em Ohio (US East) | Latência baixa entre API e banco; Render gratuito não tem região na América do Sul |
| D-54 | 2026-12-02 | Front em **Node 26 LTS** (`.nvmrc` + `@types/node` 26); Dependabot ignora majors do `@types/node`; scripts de instalação de terceiros negados por padrão (`allowScripts`) | Node 24 entrou em manutenção em out/2026 e o 26 é a LTS ativa até out/2027 (suporte até abr/2029); menos superfície de ataque na instalação |

## Pendências

| # | Pergunta | Situação |
|---|---|---|
| P-01 | Diferença entre `inactive` e `discontinued` | Resolvida (D-18) |
| P-02 | Reserva de estoque em pedido do admin | Resolvida (D-19) |
| P-03 | Dias restritos para recebimento | Resolvida (D-20) |
| P-04 | Exclusão de conta com dívida | Resolvida (D-24) |
| P-05 | Lembrete para pedidos **confirmados e não pagos** há muito tempo (não é o carrinho) | Backlog |
| P-06 | Formato do código do produto | Resolvida (D-25) |
| P-07 | Marcar itens como entregues | Resolvida (D-26) |
| P-08 | Domínio próprio | Resolvida (D-21) — reavaliar se o e-mail cair muito em spam |
| P-09 | Rótulo de `inactive` | Resolvida (D-27) |
| P-10 | Qual biblioteca de componentes usar? | Resolvida (D-32) |
| P-11 | Usar catálogo visual de peças? | Resolvida (D-33) |
| P-12 | Licença do código | Resolvida (D-36) |
| P-13 | README também em inglês | Resolvida (D-37) |
