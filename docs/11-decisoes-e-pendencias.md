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
| D-18 | 2026-11-22 | Três status de produto: `active`, `inactive` (visível, "Sem previsão de retorno", pausa temporária), `discontinued` (oculto, não volta). Remoção de produto já vendido = `discontinued`. Atualizada pela D-78 (status `draft`) e pela D-79 (`discontinued` tem volta) | P-01 respondida |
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
| D-38 | 2026-11-22 | `customers` com id próprio e `auth_user_id` opcional (substitui `profiles`); cliente sem conta permitido; `email` em `customers`, sincronizado com o login; ligação automática só por e-mail confirmado (ligação substituída pela D-63) | Preserva histórico ao excluir conta (RN-19) e permite cliente de corredor (RN-22) |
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
| D-55 | 2026-12-06 | Despertador usa `HEAD /api/health` | O cron-job.org recusava a resposta grande da página de "acordando" do Render |
| D-56 | 2026-12-06 | Banco: duas migrations (EF gerada + SQL do Supabase), aplicadas manualmente pelo dono; nomes `snake_case` via EFCore.NamingConventions; enums como texto com `check` gerado do enum; funções dos triggers no schema `private`; privilégios de `anon`/`authenticated` revogados além do RLS | Schema reproduzível e revisável; senha do banco nunca sai da máquina do dono; Data API fechada em dobro |
| D-57 | 2026-12-06 | Testes de banco em `WebApi.IntegrationTests/Database` com PostgreSQL 17 (Testcontainers) e um stub do Supabase (`auth.users` + papéis); cada teste numa transação desfeita | Testa triggers, restrições e a conferência de saldo/estoque contra Postgres real, sem tocar no Supabase |
| D-58 | 2026-12-06 | Triggers nunca bloqueiam um cadastro: e-mail em uso por outro cliente → cliente novo sem e-mail, resolvido pelo dono (ADM-22) | Uma falha no trigger desfaria o cadastro ou a confirmação no Supabase |
| D-59 | 2026-12-06 | Regras de dinheiro também no banco: comprovante só aponta para pagamento do mesmo cliente (FK composta) e gera no máximo um pagamento; pagamento com comprovante aceito não pode ser excluído; produto dado em fidelidade não pode ser excluído (`restrict`) | Revisão de código e de segurança da Fase 1: a regra vale mesmo se a aplicação errar |
| D-60 | 2026-12-06 | Dados do formulário de cadastro tratados como não confiáveis: o trigger limpa e limita o nome, só guarda telefone com 12–13 dígitos, nunca usa cliente anonimizado na sugestão de ligação e registra falhas só com o `sqlstate` | Os metadados do Supabase são digitados pela pessoa; log sem dados pessoais |
| D-61 | 2026-12-06 | Data API fechada em três camadas: desligada no painel, RLS sem políticas e privilégios revogados de `anon`, `authenticated` **e `service_role`** (tabelas, sequências, funções e padrões futuros); funções de `private` sem `execute` para `PUBLIC`; o `Down` mantém essas proteções | Revisão de segurança da Fase 1: a API não usa a Data API, então nada deve passar por ela |
| D-62 | 2026-12-06 | Migrations aplicadas pelo SQL Editor do Supabase com o script idempotente do `dotnet ef`, gerado fora do repositório; pela linha de comando, só com `VerifyFull` e senha lida sem eco | A senha do banco não passa pela máquina, pelo terminal nem pelo chat |
| D-63 | 2026-12-06 | Pré-cadastro só com nome e telefone, sem e-mail; telefone obrigatório no cadastro do site; **sem ligação automática**: conta nova com telefone igual ao de um pré-cadastro fica `awaiting_link_review`, sem fazer pedidos, até o dono ligar ou marcar "outra pessoa" (ADM-22); a tela orienta a chamar o dono no WhatsApp | Resolve o P-14: o telefone não é verificado e o e-mail deixava alguém herdar o histórico de outra pessoa. Bloquear pedidos é mais simples que um status de pedido novo (sem mexer em estoque nem saldo) |
| D-64 | 2026-12-06 | O login do dono também é cliente (o trigger cria o `customer` dele) e o front oferece um atalho para alternar entre área do cliente e painel do dono | Resolve o P-15: o dono pode comprar e testar a loja como cliente sem trocar de conta |
| D-65 | 2026-12-06 | A API conecta ao banco com um usuário próprio, `escoseller_api`: sem superusuário nem `bypassrls`, políticas de RLS só para ele, `update` em `store_settings` só nas colunas editáveis (nunca `owner_user_id`) e senha gerada pelo dono no SQL Editor. Conexão pelo pooler de sessão com `SSL Mode=VerifyFull` e o certificado raiz público do Supabase junto da API | Notas da Fase 1. Menor privilégio: um erro ou injeção na API não escolhe o dono, não lê o schema `auth` nem altera tabelas; a senha não passa pelo chat nem pelo terminal |
| D-66 | 2026-12-06 | JWT do Supabase validado pelas chaves públicas do projeto (JWKS, só ES256/RS256), emissor derivado de `Supabase__Url`, audiência `authenticated`, tolerância de 30 s, login anônimo recusado. No front, só o `@supabase/auth-js` | Nenhum segredo compartilhado na API (o segredo HS256 antigo não vale); o front nem tem um cliente capaz de consultar tabelas |
| D-67 | 2026-12-06 | Fluxos de conta: links de e-mail com `token_hash`, usados só quando a pessoa toca no botão da tela; templates pt-BR em `docs/supabase/email-templates`, sem o nome da loja; senha com 8+ caracteres, letras e números; troca de senha com a senha atual conferida pelo Supabase (*Require current password when changing password*) | Antivírus de e-mail abrem links e gastariam o link de uso único; marca fora do repo (D-35); quem pega uma sessão aberta não troca a senha sem saber a atual |
| D-68 | 2026-12-06 | Exclusão de conta (RN-19) e o aviso de cadastro aguardando validação vão para a Fase 6; o aceite da política de privacidade, para a Fase 11 | Só existe conta aguardando validação quando houver pré-cadastros, e o aviso usa o WhatsApp das configurações da loja (ambos da Fase 6); a exclusão depende do saldo e da anonimização do histórico; a política é escrita na Fase 11 |
| D-69 | 2026-12-06 | Dono e cliente identificados por consulta ao banco a cada requisição, sem claims próprias no token; a API é fechada por padrão (toda rota exige login, exceto as marcadas como públicas) | Trocar o dono ou anonimizar um cliente vale na hora; um endpoint novo esquecido sem política não fica aberto |
| D-70 | 2026-12-06 | Endpoints em Minimal APIs, um arquivo por área em `WebApi/Endpoints/`, com a política de acesso no grupo de rotas; sem controllers. OpenAPI só quando tiver quem o use. Substitui a parte "controllers" da D-50 | Menos cerimônia para endpoints finos que só chamam um caso de uso; a política declarada uma vez por área |
| D-71 | 2026-12-07 | Links de e-mail nunca deixam a pessoa logada: a confirmação termina no login com a senha; a recuperação mostra o e-mail da conta, troca a senha, encerra **todas** as sessões da conta e termina no login com a senha nova | Quem cadastra o e-mail de outra pessoa escolhe a senha e não deve ganhar uma conta confirmada por ela; um link de outra conta enviado de propósito não deixa ninguém na conta errada; quem tinha a senha antiga perde o acesso |
| D-72 | 2026-12-07 | Cadastro de novas contas fechado no Supabase Auth (*Allow new users to sign up* desligado) logo depois de criada a conta do dono; reabre na Fase 4, junto com o CAPTCHA | Sem vitrine, o cadastro aberto só serve para contas falsas, cadastros com o e-mail de outra pessoa e gasto da cota de e-mails. Login e recuperação de senha de quem já tem conta continuam funcionando |
| D-73 | 2026-12-11 | `CentralPackageTransitivePinningEnabled` ligado e `Microsoft.Bcl.Cryptography` fixado em 10.0.16 no grupo *Security* do `Directory.Packages.props`, em vez de subir EF Core e ASP.NET para 10.0.16. O pinning continua ligado depois que a fixação sair (P-18; a fixação ficou, D-75) | O pacote chega pelo `Microsoft.IdentityModel.Tokens` (JwtBearer), que ainda pede o 10.0.2, afetado pela CVE-2026-128145; o audit do NuGet barra o restore. O pacote só encaminha para o runtime: a correção real em produção é o runtime 10.0.16 da imagem Docker, e a fixação libera o audit. Subir EF Core e ASP.NET gerou conflito de versão entre projetos (CS1705), e eles não estão na CVE. O pinning mantém todos os projetos com as mesmas versões (ver D-74 e D-75) |
| D-74 | 2026-12-12 | EF Core, ASP.NET (JwtBearer, Mvc.Testing) e `dotnet-ef` em 10.0.16, com o `Microsoft.EntityFrameworkCore.Relational` fixado na versão do EF Core. A fixação do `Microsoft.Bcl.Cryptography` (D-73, P-18) continua | O Npgsql 10.0.4 ainda pede o Relational 10.0.15; sem a fixação, os projetos compilam contra versões diferentes do EF Core (CS1705). O JwtBearer 10.0.16 ainda traz o `IdentityModel` 8.19.2, que pede o Bcl 10.0.2 |
| D-75 | 2026-12-12 | A fixação do `Microsoft.Bcl.Cryptography` (D-73) fica de vez, e o Dependabot a atualiza junto com os outros pacotes do .NET num grupo só (`dotnet`, em `.github/dependabot.yml`), sem PR de major. Resolve a P-18 | Remover a fixação depois só tiraria uma linha: se o `IdentityModel` passar a pedir uma versão maior, o restore falha com erro (NU1109) em vez de rebaixar em silêncio. No grupo, os pacotes fixados como dependência indireta sobem junto com o EF Core e o ASP.NET |
| D-76 | 2026-12-12 | As imagens do `Dockerfile` ficam com a versão exata (`sdk:10.0.405`, `aspnet:10.0.16`), e o Dependabot abre um PR só com as duas a cada correção do .NET | Com a tag `10.0`, a produção só pegava a correção quando algum merge disparava um deploy, e o Render podia reaproveitar a imagem guardada. Com a versão exata, todo build usa o mesmo runtime, o CI testa a imagem nova antes da produção e o merge do PR da imagem já faz o deploy |
| D-77 | 2026-12-20 | `overrides` no `package.json` do front força o `glob` 14 dentro do `@joshwooding/vite-plugin-react-docgen-typescript`, até o Storybook 11 entrar (P-16) | O Storybook 10 instala esse gerador de documentação, que pede o `glob` 13, com 4 alertas moderados (nele e no `minimatch`); o `npm audit fix` não resolve. O risco era baixo: a cadeia é só de desenvolvimento, e o projeto usa o gerador padrão (`react-docgen`), então esse nem é carregado. Mas o alerta aberto esconderia um novo. Se um dia ligarmos o `react-docgen-typescript`, testar com o `glob` 14. O Storybook 11 não usa mais essa cadeia |
| D-78 | 2026-12-20 | Status novo `draft`: todo produto nasce como rascunho, escondido dos clientes, até o dono publicar; depois de sair do rascunho, não volta a ele | Até o `inactive` aparece na vitrine ("Sem previsão de retorno"); sem o rascunho, o produto apareceria sem foto ou como "Esgotado" durante o cadastro |
| D-79 | 2026-12-20 | Produto descontinuado pode ser reativado, com confirmação. Substitui o "não volta" da D-18 | Desfazer um engano sem recadastrar o produto, o que criaria outro código e separaria o histórico |
| D-80 | 2026-12-20 | Produto sob encomenda não usa estoque: vende com estoque zero, nunca fica "Esgotado" e o pedido não movimenta o estoque | Pela regra antiga, um produto feito só sob encomenda apareceria sempre como "Esgotado" |
| D-81 | 2026-12-20 | Produção da semana lançada numa tela só, com todos os produtos, gravada tudo ou nada; correções ficam na página de cada produto | Menos toques na tarefa semanal do dono; um erro no meio não deixa metade lançada |
| D-82 | 2026-12-20 | Salvar uma página desatualizada é recusado: a tela devolve o `updatedAt` que recebeu e, se o registro mudou depois, a API responde 409 com o aviso para recarregar. Vale agora para os dados e o status dos produtos; pedidos, pagamentos e créditos seguem a mesma regra quando chegarem | O dono usa celular e computador. Na revisão, salvar uma aba antiga fez um preço novo voltar ao antigo sem nenhum aviso: o `xmin` só protege requisições ao mesmo tempo. Movimentação de estoque não muda o `updatedAt`, então uma venda não atrapalha a edição |
| D-83 | 2026-12-20 | A correção de estoque recebe o total contado, não a variação, e o estoque que a tela mostrava antes da contagem. A API grava a diferença só se o estoque ainda é aquele; se uma venda ou uma produção o mudou, responde 409 e a tela pede para contar de novo. Se o estoque já é o total, nada muda, então reenviar não soma de novo | Escolha do dono: contar e digitar o total é mais simples que calcular a diferença, e reenviar depois de uma queda de conexão não soma de novo. O estoque visto veio da revisão de segurança: sem ele, uma venda feita durante a contagem seria desfeita em silêncio |
| D-84 | 2026-12-20 | Telas do catálogo: a produção da semana mostra um resumo antes de lançar, e a lista de produtos deixa os descontinuados numa seção recolhida no fim | Escolhas do dono: lançar a produção não se desfaz pela tela (só corrigindo produto por produto), e os descontinuados quase nunca são abertos |
| D-85 | 2026-12-21 | Fotos do produto: até 6, a primeira é a capa. A API converte cada uma em WebP de até 800 px no lado maior, mantendo a proporção, em pé e sem os dados da câmera, e guarda com nome aleatório em `<product_id>/` no bucket público `product-images` | Escolha do dono: a foto inteira, sem recorte; o recorte da vitrine fica na exibição. O WebP pequeno carrega rápido no celular e cabe folgado no Storage gratuito (cerca de 100 kB por foto); a localização gravada pelo celular não fica pública. Cache de um dia, e não de um ano: no plano gratuito, apagar não limpa a CDN, então uma foto enviada por engano some do site em até um dia |
| D-86 | 2026-12-21 | Produto só aparece na vitrine (`active` ou `inactive`) com ao menos uma foto: publicar ou pausar sem foto é recusado, e a última foto de um produto na vitrine não pode ser excluída | Escolha do dono: a vitrine não mostra produto sem foto. Os que já estavam à venda sem foto continuam no ar |
| D-87 | 2026-12-21 | A API usa uma *secret key* própria (`Supabase__SecretKey`) no lugar da `service_role`. O servidor recusa corpos acima de 64 kB, menos o envio de foto (até 6 MB, com o limite de 5 MB explicado pela API) | A chave tem o mesmo poder da `service_role`, que a Fase 6 também vai precisar, mas é só da API: revogar não afeta mais nada. O limite pequeno barra requisições enormes antes de a API lê-las |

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
| P-14 | RN-22: manter a ligação **automática** por e-mail confirmado? Risco apontado na revisão de segurança: alguém que conhece o e-mail de um cliente cadastrado pelo dono cria a conta antes dele, com uma senha própria; quando o cliente clica no link de confirmação, a conta é ligada ao cadastro dele e quem a criou passa a ver o histórico e a fazer pedidos no saldo dele | Resolvida (D-63): sem ligação automática; o dono valida cada ligação |
| P-15 | O login do dono também vira cliente (o trigger cria um `customer` quando ele confirma o e-mail). Como tratar? | Resolvida (D-64): o dono também é cliente, com atalho para alternar entre as áreas |
| P-16 | Quando atualizar o Storybook para a versão 11? | Aguardando a 11.1 estável (em alpha em 2026-12-20), que corrige a regressão da 11.0 nos trechos de código. A documentação automática de props da 11 também pede o TypeScript 7.1, já estável: subir o TypeScript (o projeto usa o 7.0) antes ou junto. Ao atualizar, remover o `override` do `glob` (D-77). PRs do Dependabot para a 11 ficam abertos, sem merge, até lá |
| P-17 | Fechar o cadastro de novas contas (*Allow new users to sign up*) depois de criar a conta do dono, até a Fase 4? Recomendado pela revisão de segurança: sem vitrine ainda, o cadastro aberto só serve para contas falsas, cadastros com o e-mail de outra pessoa e gasto da cota de e-mails | Resolvida (D-72) |
| P-18 | Quando remover a fixação do `Microsoft.Bcl.Cryptography` (D-73)? | Resolvida (D-75): a fixação fica, e o Dependabot a atualiza |

## Notas para as próximas fases

Itens das revisões que só fazem sentido quando o código chegar lá (os já feitos viram decisões, como a D-65):

| Fase | Nota |
|---|---|
| 3 em diante | Se a lista de produtos ganhar a troca de status, ela precisa devolver o `updatedAt` de cada produto (hoje só a página do produto devolve, D-82) |
| 4 | A vitrine mostra a capa (`coverImageUrl`) e recorta só na exibição: as fotos guardam a proporção original (D-85) |
| 4 | A vitrine filtra pelos status que **podem** aparecer (`active` e `inactive`), com DTO próprio e teste: um status novo nunca aparece por esquecimento |
| 4 | O site é um pacote só, de 756 kB (o Vite avisa acima de 500 kB): carregar as páginas do painel sob demanda (`React.lazy`), para o cliente não baixar as telas do dono |
| 4 | `ApplyStockMovementsAsync` abre a própria transação: adaptar para a confirmação do pedido gravar pedido, saldo e estoque numa só (RN-06) |
| 4 | Pedido de um produto excluído naquele instante: a chave estrangeira recusa a gravação; responder com um aviso, não com erro 500 |
| 6 | Pagamento ou crédito enviado duas vezes soma duas vezes: uma chave por envio, com índice único no banco |
| 6 | RN-19: anonimizar o cliente (inclusive `notes` e arquivos de comprovante) **antes** de excluir o login (D-68), e procurar o nome dele nas observações das correções de estoque (`stock_movements.notes`), que não são ligadas a ninguém |
| 6 | Aviso fixo de cadastro aguardando validação, com o botão do WhatsApp da loja (RN-22, D-68; tela em docs/06) |
| 11 | Aceite da política de privacidade no cadastro (D-68) |
| 11 | CSP junto com a decisão sobre o Storybook na mesma origem do site (doc 07) |
| 4 | Pedidos falsos podem esgotar o estoque: CAPTCHA no cadastro e na recuperação de senha (gratuito, RNF-06; o Supabase Auth aceita CAPTCHA nos dois) e limite de pedidos em aberto por cliente |
| 4 | Religar *Allow new users to sign up* no Supabase quando a vitrine e o CAPTCHA estiverem no ar (D-72) |
| 4 | Antes de religar o cadastro: o trigger que cria o cliente tira do nome só os caracteres de controle; deve tirar também as marcas de direção do texto e as quebras de linha Unicode, que a API já recusa (`SingleLineText`) |
| 4 | Opcional: limpar logins não confirmados há mais de alguns dias (job `pg_cron` no Supabase), para um e-mail cadastrado por outra pessoa não ficar preso |
| 4 e 5 | Cancelar ou editar um pedido devolve o estoque pelas movimentações do próprio pedido, não pela marca "sob encomenda" atual do produto (RN-08, D-80) |
| 3 em diante | Nome do cliente é texto não confiável: telas, PDFs, e-mails e CSV nunca o interpretam como HTML, link ou fórmula |
