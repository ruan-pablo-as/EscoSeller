# 02 — Requisitos funcionais

Cada requisito tem um ID estável. Use-o em branches, commits e testes (ex.: `feat(ADM-03): adiciona status do produto`).
Prioridade: **M** = obrigatório no MVP · **D** = desejável · **F** = futuro/backlog.

## Administrador (`ADM`)

### Produtos e estoque
| ID | Requisito | Prio |
|---|---|---|
| ADM-01 | Cadastrar, editar e listar produtos (nome, descrição, preço unitário, "sob encomenda"); código `EC001` gerado automaticamente; o produto nasce como rascunho, escondido dos clientes (RN-01) | M |
| ADM-02 | Enviar várias imagens por produto, definir a capa e a ordem | M |
| ADM-03 | Alterar o status do produto (`draft`, `active`, `inactive`, `discontinued`) — ver RN-01 | M |
| ADM-04 | Lançar a produção da semana de todos os produtos numa tela só, corrigir o estoque de um produto e ver o histórico de movimentações dele (RN-23) | M |
| ADM-05 | Remover produto: exclusão física só se nunca foi vendido; caso contrário, `discontinued` | M |

### Clientes e contato
| ID | Requisito | Prio |
|---|---|---|
| ADM-06 | Listar clientes com nome, telefone, e-mail, saldo atual (RN-10) e se têm conta | M |
| ADM-21 | Pré-cadastrar e editar cliente sem conta (só **nome e telefone**, sem e-mail) para lançar pedidos e pagamentos (RN-22) | M |
| ADM-22 | Revisar as contas novas cujo telefone bate com um pré-cadastro: **ligar** ao pré-cadastro ou marcar como **outra pessoa**; ligar também manualmente qualquer pré-cadastro a uma conta (RN-22) | M |
| ADM-07 | Abrir conversa no WhatsApp de um cliente (link `wa.me`) e enviar e-mail | M |
| ADM-08 | Selecionar vários clientes e gerar mensagens em lote: lista de links `wa.me` com texto pré-preenchido e/ou e-mail em lote via SMTP | D |

### Pedidos
| ID | Requisito | Prio |
|---|---|---|
| ADM-09 | Lançar pedido em nome de um cliente. Se lançado como **Pago**, já nasce confirmado e quitado; senão fica **aguardando aprovação do cliente** | M |
| ADM-10 | Ver todos os pedidos, filtrar por cliente, status e data de recebimento | M |
| ADM-11 | Editar ou cancelar pedidos (mesmas regras do cliente) | M |
| ADM-20 | Receber e-mail quando um cliente pedir para dia restrito ou produto sob encomenda, com os dados para contato (RN-18) | M |

### Financeiro
| ID | Requisito | Prio |
|---|---|---|
| ADM-12 | Lançar, editar e excluir pagamentos de um cliente (valor, data, forma, observação) | M |
| ADM-13 | Ver comprovantes Pix enviados pelos clientes e, a partir deles, aceitar (gera pagamento) ou recusar | M |
| ADM-14 | Lançar, editar e excluir créditos de um cliente (valor livre + motivo), que abatem a dívida / próximos pedidos | M |
| ADM-15 | Resgate de fidelidade: escolher um produto e lançar crédito no valor do produto (motivo `loyalty`) | M |
| ADM-16 | Configurar dados da loja: chave Pix, nome/cidade do recebedor, nome do titular como aparece no banco, WhatsApp de contato, e-mail de notificações, dias da semana restritos para recebimento | M |

### Painéis
| ID | Requisito | Prio |
|---|---|---|
| ADM-17 | Métricas: vendido e recebido por mês, montante anual, e por cliente: saldo atual (RN-10), pago no mês, pago no ano | M |
| ADM-18 | Calendário mensal com a quantidade de itens por dia de recebimento; ao clicar no dia, lista por cliente com produtos e quantidades | M |
| ADM-19 | Painel de promoções exibidas abaixo do Pix na tela do cliente | F |

## Cliente (`CLI`)

### Conta
| ID | Requisito | Prio |
|---|---|---|
| CLI-01 | Cadastro (nome, telefone **obrigatório**, e-mail, senha), confirmação por e-mail, login, recuperação de senha | M |
| CLI-02 | Alterar dados pessoais (nome, telefone) e senha | M |

### Tela inicial (nesta ordem)
| ID | Requisito | Prio |
|---|---|---|
| CLI-03 | Bloco Pix: QR Code e "Pix copia e cola" com botão copiar. Se o cliente estiver devendo, o código já leva o valor devido. Aviso fixo para conferir o nome do recebedor no banco (RN-14) | M |
| CLI-04 | Contato do vendedor: telefone + botão "Enviar mensagem" (abre WhatsApp) | M |
| CLI-05 | Saldo atual (devedor, em dia ou crédito — RN-10) + botão "Ver pendências (PDF)" | M |
| CLI-06 | Enviar comprovante do Pix (imagem/PDF + valor + observação); o dono recebe por e-mail com os dados do cliente | M |
| CLI-07 | Vitrine de produtos: foto, nome, descrição parcial (expansível), preço unitário, disponibilidade, seletor de quantidade limitado ao estoque (sob encomenda não tem esse limite, RN-21) | M |
| CLI-08 | Exibir "Esgotado" (RN-02) e "Sem previsão de retorno" (`inactive`), sem permitir adicionar; `draft` e `discontinued` não aparecem | M |

### Carrinho e pedidos
| ID | Requisito | Prio |
|---|---|---|
| CLI-09 | Carrinho com quantidades variadas; cada linha tem **data de recebimento**. O mesmo produto pode aparecer em linhas com datas diferentes | M |
| CLI-10 | Observação livre no pedido (ex.: horário desejado) | M |
| CLI-11 | Confirmar o pedido: lança o total como débito no saldo (RN-10) e baixa o estoque | M |
| CLI-12 | Ver pedidos aguardando sua aprovação (lançados pelo dono) e aprovar ou recusar | M |
| CLI-13 | Ver histórico de pedidos com status, total, valor pago e em aberto | M |
| CLI-14 | Alterar ou cancelar pedido enquanto não estiver totalmente pago | M |
| CLI-15 | Painel pessoal: comprado no mês, pendente, mês anterior, itens mais comprados (inspirado em referências externas, doc 10) | D |
| CLI-16 | Favoritar produtos | F |
| CLI-17 | Aviso para entrar em contato (com botão do WhatsApp) ao escolher dia restrito ou produto sob encomenda; o pedido continua permitido (RN-18) | M |

## Requisitos não funcionais

| ID | Requisito |
|---|---|
| RNF-01 | Mobile-first: a maior parte do uso será no celular |
| RNF-02 | Custo zero de hospedagem no início (planos gratuitos) |
| RNF-03 | Tolerar o "cold start" do Render com estados de carregamento claros |
| RNF-04 | Acessibilidade: contraste AA, foco visível, alvos de toque ≥ 44 px |
| RNF-05 | LGPD: coletar o mínimo, permitir exclusão da conta (ver 07 e RN-19) |
| RNF-06 | Somente bibliotecas e ferramentas (inclusive de build e CI) 100% gratuitas e de licença permissiva (MIT, Apache 2.0, BSD); nada com licença comercial por faturamento, uso ou tipo de conta |
| RNF-07 | Marca fora do código: nome e imagens vêm de configuração e de storage externo; o repositório público não contém artes da marca (D-35) |
| RNF-08 | Legibilidade: um dev júnior+ entende o código sem depender de comentários (docs/12) |
