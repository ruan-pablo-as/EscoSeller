# 03 — Regras de negócio

Regras com ID (`RN-*`) para referência em código e testes. Toda regra aqui deve ter teste no Domain
ou na Application.

## Produtos

### RN-01 — Status do produto

| Status (`ProductStatus`) | Aparece para o cliente? | Pode ser comprado? | Rótulo exibido | Significado |
|---|---|---|---|---|
| `active` | Sim | Sim, se estoque > 0 | — (ou "Esgotado" se estoque = 0) | Venda normal |
| `inactive` | Sim | Não | "Sem previsão de retorno" | Pausa temporária por problema interno; provavelmente volta |
| `discontinued` | **Não** | Não | — | Descontinuado de verdade; não volta |

### RN-02 — Esgotado
"Esgotado" **não é status**: é derivado de `stock_quantity = 0` em um produto `active`.

### RN-03 — Remoção
Produto que aparece em qualquer `order_item` não pode ser excluído fisicamente; a ação "remover"
passa a ser `discontinued`. Produto nunca vendido pode ser excluído (com as imagens).

### RN-04 — Preço congelado
O `order_item` guarda `unit_price` e `product_name` do momento da compra. Mudar o preço do produto
não altera pedidos existentes.

### RN-20 — Código do produto
Gerado automaticamente e sequencial no formato `EC001`, `EC002`… Não é editável.

### RN-21 — Produto sob encomenda
Produto com `made_to_order = true` precisa ser combinado com antecedência: segue a regra de aviso e
contato da RN-18.

### RN-23 — Movimentação de estoque
- Toda alteração de `stock_quantity` gera um `stock_movement` com a variação (`quantity_change`, com sinal) e o motivo:
  `production` (entrada da produção), `sale` (pedido confirmado ou reservado), `cancellation` (pedido cancelado/recusado
  ou item removido na edição), `adjustment` (correção manual).
- `stock_quantity` nunca é editado diretamente, só por movimentações.

## Pedidos

### RN-05 — Ciclo de vida

```
                   (cliente finaliza carrinho)
                ┌──────────────────────────────► confirmed ──► (quitado integralmente = "Pago")
 cliente ───────┘                                   │  ▲
                                                    │  │ edição
 admin lança     ┌─► awaiting_customer_approval ────┤  │
 (não pago) ─────┘          │ cliente aprova ───────┘──┘
                            │ cliente recusa ─────► rejected
 admin lança como Pago ──────────────────────────────► confirmed + pagamento do valor total
 confirmed (não quitado) ── cancelar ──► cancelled
```

- `OrderStatus`: `awaiting_customer_approval`, `confirmed`, `rejected`, `cancelled`.
- A situação de pagamento é **derivada** (não armazenada): `open` (nada pago), `partially_paid`, `paid`.
- "Pago" = `confirmed` com valor quitado igual ao total.

### RN-06 — Efeitos da confirmação
Ao entrar em `confirmed`, na **mesma transação**:
1. `customers.balance` diminui o total do pedido (RN-10);
2. o estoque de cada item é baixado, com um `stock_movement` de motivo `sale`, exceto se já foi reservado (RN-09);
   falha a operação inteira se algum item não tiver estoque;
3. saldo positivo (crédito) do cliente cobre o pedido automaticamente, porque a situação de pagamento é calculada
   sobre o saldo (RN-11).

### RN-07 — Data de recebimento
Cada item tem `delivery_date` (data, sem hora). Deve ser **hoje ou futura** no momento da criação.
Horário desejado vai em `notes` do pedido. Dias com restrição: ver RN-18.

### RN-08 — Edição e cancelamento
- Permitidos a qualquer momento, pelo cliente ou pelo admin, **enquanto o pedido não estiver quitado integralmente**.
- Edição ajusta o estoque pela diferença (devolve o que saiu, baixa o que entrou) e o saldo pela diferença do total.
- Cancelamento devolve todo o estoque do pedido (`stock_movement` `cancellation`) e soma o total de volta ao saldo.
- Se parte do pedido já estava quitada, nada extra precisa ser feito: o valor volta sozinho ao saldo e passa a
  cobrir o próximo pedido em aberto, ou fica como crédito disponível.

### RN-09 — Pedido lançado pelo admin
- Lançado como **Pago**: nasce `confirmed` e gera um pagamento do valor total (forma escolhida).
- Lançado **não pago para cliente com conta**: nasce `awaiting_customer_approval` e **já baixa o estoque** (reserva),
  porque os itens geralmente já foram entregues. Ainda não entra no saldo.
- Lançado **não pago para cliente sem conta** (RN-22): nasce `confirmed`, porque não há quem aprove.
- Se não houver estoque suficiente, o lançamento falha.
- **Cliente aprova:** o pedido vira `confirmed` e entra no saldo (sem baixar estoque de novo).
- **Cliente recusa** (ou admin cancela antes da aprovação): o estoque reservado volta.

### RN-18 — Dias restritos e produtos sob encomenda
- **Dias restritos:** por padrão **segunda-feira, sábado e domingo** (configurável em `store_settings`).
- Quando o cliente escolhe um dia restrito ou adiciona um produto `made_to_order`, a interface mostra um
  aviso para ele **entrar em contato pelo WhatsApp e garantir o recebimento**, com o botão de contato.
- O pedido **não é bloqueado**. O item é gravado com `requires_owner_contact = true`.
- Ao confirmar um pedido de origem `customer` com itens marcados (ou ao editar e incluir novos itens
  marcados), a API envia **e-mail ao dono** com nome, telefone e e-mail do cliente, os itens marcados
  (produto, quantidade, data, motivo), a observação do pedido e o link `wa.me` do cliente.
- Pedidos lançados pelo admin não geram esse e-mail.
- Falha no envio do e-mail **não desfaz** o pedido: o erro é registrado e o item continua com destaque
  no painel de pedidos e no calendário.

## Financeiro

### RN-10 — Saldo do cliente
Ponto de vista da conta do cliente, como um extrato bancário. O saldo fica **gravado** em `customers.balance`
(D-39) e é atualizado na mesma transação de toda operação que mexe em dinheiro:

| Operação | Efeito no saldo |
|---|---|
| Pedido confirmado (inclusive aprovado pelo cliente) | − total |
| Pedido `confirmed` editado | − diferença do total |
| Pedido `confirmed` cancelado | + total |
| Pedido aguardando aprovação criado, recusado ou cancelado | nenhum (só o estoque reservado muda, RN-09) |
| Pagamento lançado / editado / excluído | + valor / ± diferença / − valor |
| Crédito lançado / editado / excluído | + valor / ± diferença / − valor |

Verdade de referência (conferida em teste e por consulta):

```
saldo = Σ pagamentos + Σ créditos − Σ total dos pedidos confirmed
```

| Saldo | Significado | Exibição |
|---|---|---|
| Negativo | O cliente deve | "Saldo devedor: R$ 27,50" em vermelho (valor sem sinal) |
| Zero | Em dia | "Tudo em dia" |
| Positivo | O cliente tem crédito | "Crédito disponível: R$ 5,00" em verde |

- O saldo **nunca é digitado**: só muda como efeito das operações acima.
- A API devolve o valor com sinal (`balance`); o front escolhe o rótulo pela tabela acima, sem
  mostrar "saldo devedor negativo" (evita dupla negação).

### RN-11 — Pagamentos
- Lançados pelo admin (ou gerados ao aceitar um comprovante, ou ao lançar pedido "Pago").
- Lançamento errado: o admin **edita** ou **exclui** (D-41). O saldo é ajustado pela diferença ou desfeito.
- A situação de cada pedido (`open`, `partially_paid`, `paid`) é **calculada**, não gravada: pagamentos + créditos
  do cliente cobrem os pedidos `confirmed` do mais antigo para o mais novo. Sobra = crédito disponível.
- Formas: `pix`, `cash`, `other`.

### RN-12 — Créditos
- Lançados pelo admin com motivo: `loyalty` (fidelidade), `adjustment`, `other`. Editáveis e excluíveis como os pagamentos.
- Aumentam o saldo e, por isso, cobrem os pedidos em aberto do mais antigo para o mais novo e, se sobrar, o próximo pedido.
- **Fidelidade (`loyalty`):** o admin escolhe um produto; o valor do crédito é o preço atual dele, e o
  `product_id` fica registrado para histórico.

### RN-13 — Comprovante Pix
- O cliente envia arquivo (imagem ou PDF, até 5 MB), valor informado e observação.
- O sistema guarda no bucket privado e envia e-mail ao dono com: nome, telefone, e-mail do cliente,
  valor informado, saldo atual e o arquivo em anexo.
- O comprovante **não** dá baixa sozinho: fica `pending` até o admin aceitar (gera pagamento) ou recusar.
- Se o pagamento gerado for excluído depois, o comprovante volta para `pending`.
- O **arquivo** é apagado 90 dias após a análise (aceite ou recusa); o registro do comprovante permanece (D-42).

### RN-14 — Pix
- Chave fixa configurada pelo admin. O "copia e cola" é um **BR Code estático** gerado pela API,
  com o valor devido (módulo do saldo) quando o saldo é negativo, e sem valor quando é zero ou positivo.
- Não há gateway nem confirmação automática.
- **Antifraude (D-34):** junto do QR e do "copia e cola", a tela e o PDF mostram sempre o aviso
  "Antes de pagar, confira no app do seu banco se o recebedor é **{pix_holder_name}**". O nome vem de
  `store_settings.pix_holder_name`, que deve ser **exatamente** o nome do titular exibido pelo banco.

## Conta

### RN-19 — Exclusão de conta
- Cliente com saldo negativo (devendo) **não pode** excluir a própria conta: a tela orienta a quitar antes.
- Com saldo zero ou positivo: o login é excluído no Supabase (`auth_user_id` fica vazio), o `customer` é
  anonimizado (nome "Cliente removido", e-mail e telefone apagados, `anonymized_at` preenchido) e pedidos, pagamentos
  e créditos continuam no histórico, sem dados pessoais. O admin pode fazer o mesmo manualmente em casos especiais.

### RN-22 — Cliente sem conta
- O admin pode cadastrar um cliente só com nome (telefone e e-mail opcionais) e lançar pedidos, pagamentos e
  créditos para ele normalmente.
- Pedidos lançados para cliente sem conta não têm aprovação do cliente: nascem `confirmed` (ou "Pago").
- Quando essa pessoa criar conta e **confirmar o e-mail**, o cadastro é ligado automaticamente se o e-mail for o mesmo.
- Ligação por telefone ou entre e-mails diferentes: só manual, pelo admin (o telefone não é verificado; evita que
  alguém herde o histórico de outra pessoa).

## Métricas (ADM-17)

### RN-15 — Bases de cálculo
- **Vendido** no período: soma dos pedidos `confirmed` pela data de confirmação.
- **Recebido** no período: soma dos pagamentos pela `paid_at`. Créditos aparecem separados, não como recebimento.
- **Por cliente:** saldo atual (RN-10), pago no mês corrente, pago no ano corrente.

## Calendário (ADM-18)

### RN-16 — Agrupamento
- Agrupa `order_items` de pedidos `confirmed` por `delivery_date`.
- Itens de pedidos `awaiting_customer_approval` aparecem destacados à parte (não somam no total do dia).
- Itens com `requires_owner_contact` têm destaque visual (RN-18).

## PDF de pendências (CLI-05)

### RN-17 — Conteúdo
1. Cabeçalho: logo, nome do cliente, data de emissão.
2. **Resumo:** total em aberto, pagamentos e créditos do mês, saldo (rótulos da RN-10).
3. **A pagar:** pedidos em aberto — data do pedido, data de recebimento, item, qtd, valor unitário,
   subtotal, já pago no pedido, pendente.
4. **Pagamentos e créditos recentes** (últimos 90 dias): data, tipo, valor.
5. Rodapé: QR Code Pix e "copia e cola" com o valor devido.

Uma tabela por assunto, poucas colunas, valores alinhados à direita, legível em A4 e no celular.
