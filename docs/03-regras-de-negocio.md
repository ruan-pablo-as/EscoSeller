# 03 — Regras de negócio

Regras com ID (`RN-*`) para referência em código e testes. Toda regra aqui deve ter teste no Domain
ou na Application.

## Produtos

### RN-01 — Status do produto

| Status (`ProductStatus`) | Aparece para o cliente? | Pode ser comprado? | Rótulo exibido | Significado |
|---|---|---|---|---|
| `draft` | **Não** | Não | — ("Rascunho" no painel) | Em preparação: o dono ainda ajusta preço, fotos e estoque |
| `active` | Sim | Sim, se estoque > 0 ou sob encomenda (RN-21) | — (ou "Esgotado", RN-02) | Venda normal |
| `inactive` | Sim | Não | "Sem previsão de retorno" | Pausa temporária por problema interno; provavelmente volta |
| `discontinued` | **Não** | Não | — ("Descontinuado" no painel) | Saiu de linha |

- Todo produto **nasce `draft`** e só aparece para os clientes quando o dono o publica (D-78). Nome e preço já são
  obrigatórios no rascunho, mas podem mudar a qualquer momento.
- Do rascunho, o produto vai para qualquer um dos outros três status e **não volta a ser `draft`**. Os outros três trocam
  entre si, inclusive `discontinued` → `active`: descontinuar por engano tem volta, com confirmação na tela (D-79).
- Para aparecer na vitrine (`active` ou `inactive`), o produto precisa de **ao menos uma foto** (D-86, RN-24).
- Limites do cadastro: nome com até 80 caracteres, em uma linha só; descrição com até 1.000, com quebras de linha se
  quiser; preço de até R$ 9.999,99. Nenhum texto digitado aceita caracteres invisíveis, como os de controle e as marcas
  que invertem a direção do texto (elas fariam um nome aparecer de trás para frente).

### RN-02 — Esgotado
"Esgotado" **não é status**: é derivado de `stock_quantity = 0` em um produto `active` que **não** é sob encomenda.

### RN-03 — Remoção
Produto que aparece em qualquer `order_item` ou que foi dado em crédito de fidelidade (RN-12) não pode ser excluído
fisicamente; a ação "remover" passa a ser `discontinued`. Produto nunca vendido pode ser excluído (com as imagens).
O próprio banco garante a regra (`on delete restrict`, doc 04).

### RN-24 — Fotos do produto
- Até **6 fotos** por produto, em JPG, PNG ou WebP de até 5 MB cada. A **primeira é a capa**; o dono escolhe a capa e
  a ordem (ADM-02).
- A API converte cada foto antes de guardar: WebP com no máximo 800 px no lado maior, mantendo a proporção, em pé
  (aplica a orientação que a câmera anotou) e sem os dados da câmera, como a localização (D-85).
- Um produto na vitrine (`active` ou `inactive`) precisa de ao menos uma foto: publicar ou pausar sem foto é recusado,
  e a última foto dele não pode ser excluída; o dono envia outra antes (D-86). `draft` e `discontinued` podem ficar
  sem foto. Produtos que já estavam à venda sem foto antes da regra continuam no ar.
- Excluir uma foto apaga o arquivo; excluir o produto (RN-03) apaga os arquivos de todas as fotos dele. Quem já tinha
  o endereço da foto ainda pode abri-la por até um dia (cache da CDN, D-85). Descontinuar mantém as fotos.

### RN-04 — Preço congelado
O `order_item` guarda `unit_price` e `product_name` do momento da compra. Mudar o preço do produto
não altera pedidos existentes.

### RN-20 — Código do produto
Gerado automaticamente e sequencial no formato `EC001`, `EC002`… (pelo menos 3 dígitos: depois do `EC999` vem o
`EC1000`). Não é editável.

### RN-21 — Produto sob encomenda
Produto com `made_to_order = true` precisa ser combinado com antecedência: segue a regra de aviso e
contato da RN-18. Ele **não usa estoque** (D-80): pode ser comprado com estoque zero, nunca aparece como "Esgotado",
o pedido não movimenta o estoque dele e ele não recebe produção nem correção. Se já tinha estoque quando foi marcado
como sob encomenda, a quantidade fica guardada e volta a valer se ele for desmarcado.

### RN-23 — Movimentação de estoque
- Toda alteração de `stock_quantity` gera um `stock_movement` com a variação (`quantity_change`, com sinal) e o motivo:
  `production` (entrada da produção), `sale` (pedido confirmado ou reservado), `cancellation` (pedido cancelado/recusado
  ou item removido na edição), `adjustment` (correção manual).
- `stock_quantity` nunca é editado diretamente, só por movimentações. Produto novo começa com zero.
- **Produção (`production`):** o dono lança a quantidade de vários produtos de uma vez (D-81). Entra tudo ou nada: se um
  item for inválido, nenhum é lançado.
- **Correção (`adjustment`):** em um produto, o dono informa quantas unidades estão livres para venda agora (sem contar
  as que já são de pedidos), com observação opcional, e a API grava a diferença para o estoque atual (D-83). Serve para
  contagem, perda ou descarte. A tela manda junto o estoque que mostrava antes da contagem: se uma venda, uma produção
  ou outra correção o mudou desde então, nada é gravado e a tela pede para contar de novo, em vez de desfazer aquela
  movimentação. Se o estoque já é o total contado, nada muda ("O estoque já é N."), então enviar o mesmo total de novo
  não soma.
- A observação da correção **não leva nome nem outro dado de cliente**: ela não é ligada a ninguém, então continuaria ali
  depois da exclusão da conta da pessoa (RN-19).
- Limites, só contra erro de digitação: 10.000 unidades por lançamento, 200 produtos por produção e 200 caracteres na
  observação, em uma linha só e sem caracteres invisíveis.
- `sale` e `cancellation` só nascem de pedidos, nunca de um lançamento manual.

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
2. o estoque de cada item é baixado, com um `stock_movement` de motivo `sale`, exceto se já foi reservado (RN-09) ou se
   o produto é sob encomenda (RN-21); falha a operação inteira se algum item não tiver estoque;
3. saldo positivo (crédito) do cliente cobre o pedido automaticamente, porque a situação de pagamento é calculada
   sobre o saldo (RN-11).

### RN-07 — Data de recebimento
Cada item tem `delivery_date` (data, sem hora). Deve ser **hoje ou futura** no momento da criação.
Horário desejado vai em `notes` do pedido. Dias com restrição: ver RN-18.

### RN-08 — Edição e cancelamento
- Permitidos a qualquer momento, pelo cliente ou pelo admin, **enquanto o pedido não estiver quitado integralmente**.
- Edição ajusta o estoque pela diferença (devolve o que saiu, baixa o que entrou) e o saldo pela diferença do total.
- Cancelamento devolve todo o estoque do pedido (`stock_movement` `cancellation`) e soma o total de volta ao saldo.
  A quantidade devolvida é a que o pedido **de fato baixou** (pelas movimentações dele): um item sob encomenda não baixou
  nada, mesmo que o produto tenha deixado de ser sob encomenda depois.
- Se parte do pedido já estava quitada, nada extra precisa ser feito: o valor volta sozinho ao saldo e passa a
  cobrir o próximo pedido em aberto, ou fica como crédito disponível.

### RN-09 — Pedido lançado pelo admin
- Lançado como **Pago**: nasce `confirmed` e gera um pagamento do valor total (forma escolhida).
- Lançado **não pago para cliente com conta**: nasce `awaiting_customer_approval` e **já baixa o estoque** (reserva),
  porque os itens geralmente já foram entregues. Ainda não entra no saldo.
- Lançado **não pago para cliente sem conta** (RN-22): nasce `confirmed`, porque não há quem aprove.
- Se não houver estoque suficiente, o lançamento falha (produto sob encomenda não usa estoque, RN-21).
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
- Se o pagamento gerado for excluído depois, o comprovante volta para `pending`. A API faz as duas coisas na mesma
  transação, nesta ordem: o banco não deixa excluir um pagamento enquanto houver comprovante aceito apontando para ele.
- Um comprovante só pode gerar pagamento do **mesmo cliente**, e um pagamento vem de no máximo um comprovante
  (garantido pelo banco, doc 04).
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
- Ordem: primeiro anonimizar o `customer` — inclusive as observações livres (`notes`) dos pedidos, pagamentos,
  créditos e comprovantes dele, que podem conter dados pessoais — e apagar os arquivos de comprovante; só depois excluir
  o login. Assim, uma falha no meio do caminho nunca deixa dados pessoais para trás. Um cliente anonimizado nunca entra
  numa revisão de ligação (RN-22).
- As observações das correções de estoque não são ligadas a ninguém (RN-23). Se o nome da pessoa aparecer em alguma,
  ele vira "cliente removido" na mesma etapa.

### RN-22 — Cliente sem conta
- O admin **pré-cadastra** o cliente só com **nome e telefone** (sem e-mail) e lança pedidos, pagamentos e créditos
  para ele normalmente.
- Pedidos lançados para cliente sem conta não têm aprovação do cliente: nascem `confirmed` (ou "Pago").
- A ligação entre o pré-cadastro e a conta que a pessoa criar é **sempre feita pelo admin**, nunca automática: o
  telefone digitado no cadastro não é verificado, e ninguém pode herdar o histórico de outra pessoa (D-63).
- Quando a pessoa cria a conta e confirma o e-mail, ela recebe um cliente novo, com saldo zero. Se o telefone dela
  bater com o de um pré-cadastro (sem conta e não anonimizado), esse cliente novo fica **aguardando a validação do
  pré-cadastro**:
  - ela entra no site e vê os produtos, mas **não pode fazer pedidos**; a tela explica que a loja precisa confirmar o
    cadastro e oferece o botão do WhatsApp do dono para agilizar;
  - o admin recebe a sugestão no painel (ADM-22) e escolhe:
    - **Ligar:** o pré-cadastro passa a ter a conta e o e-mail dela, e o cliente novo (vazio) é descartado, tudo na
      mesma transação. Se o admin tiver lançado algo para o cliente novo nesse meio-tempo, a ligação é recusada com
      aviso, para nenhum valor sumir;
    - **Outra pessoa:** o cliente novo é liberado e segue como cliente normal.
- Se o telefone não bater com nenhum pré-cadastro, a conta já nasce liberada. O admin ainda pode ligar manualmente
  qualquer pré-cadastro a uma conta (ADM-22), com as mesmas regras.
- Trocar o telefone depois, em "Minha conta", para o de um pré-cadastro tem o mesmo efeito: a conta volta a
  **aguardar a validação**. Sem isso, bastaria se cadastrar com outro telefone e trocá-lo em seguida.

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
