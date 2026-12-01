# 10 — Referências externas

Anotações de sistemas de venda semelhantes que serviram de inspiração (visão de cliente, somente leitura).
Sistemas de terceiros não são nomeados nesta documentação, e nenhum dado pessoal visto neles foi registrado.

## Padrões observados

### Estrutura geral
- App mobile-first, cabeçalho com avatar/nome do usuário e marca à direita.
- **Navegação inferior fixa:** Comprar · Minhas compras · Alterar senha · Sair.
- Botão flutuante de carrinho (canto inferior direito).

### Tela de compras (de cima para baixo)
1. **Cartão Pix:** QR Code, instrução e a chave com botão **Copiar**.
2. **Cartão de contato:** nome e telefone do vendedor, botão largo "Enviar mensagem" (link `wa.me`).
3. **Cartão de saldo:** saldo devedor em destaque + botão "Ver pendências (PDF)".
4. **Banner de promoção:** título, descrição, preço de/por, botão para ver os produtos.
5. **Produtos:** tabela com favorito, código, foto, nome, preço, estoque (ou "Esgotado"), campo de quantidade e
   botão "Adicionar ao carrinho" (desabilitado se esgotado).
6. **Pedidos aguardando confirmação** (lançados pelo vendedor).
7. **Histórico de compras:** data/hora, "Em aberto" ou "Pago", itens com preço unitário, total e valor pago.

### Carrinho
- Modal para conferir os itens, com estado vazio e botões "Voltar" e "Concluir pedido".
- Sem data de recebimento por item.

### Painel do cliente
- Cartões: comprado no mês (com variação % vs mês anterior), pendente de pagamento (% em aberto), comprado no mês
  anterior, 3 itens mais comprados.
- Lista "compras por mês": mês, nº de compras, total, "Pago" ou "Pendente".

### PDF de pendências
- Título, cliente, data de emissão; tabela data · item · valor · pendente; saldo devedor total.
- Pontos fracos: o pendente fica em linha separada (confunde a leitura), sem data de recebimento, sem pagamentos
  feitos, sem Pix para pagar. Nosso formato corrige isso (RN-17).

## O que vamos aproveitar
- Ordem da tela inicial (Pix → contato → saldo → produtos) — já pedida pelo dono.
- Botão de copiar a chave, WhatsApp via `wa.me`, botão flutuante de carrinho.
- Seção de pedidos aguardando aprovação.
- Painel pessoal do cliente (CLI-15) e favoritos (CLI-16, backlog).

## O que faremos diferente
- Pix com valor no "copia e cola" e aviso para conferir o recebedor (RN-14).
- Vitrine em **cartões** (melhor no celular) com descrição parcial, em vez de tabela larga.
- Data de recebimento por item e observação no pedido.
- Identidade visual própria (doc 06), em vez de visual genérico.
