# 01 — Visão geral

## O negócio

A Escobar Cookies produz cookies (produção geralmente semanal) e vende principalmente no ambiente de
trabalho do dono, passando pelos andares e oferecendo às pessoas. **Não há entrega nem retirada formal**:
o cliente informa a **data** em que quer receber cada item e, se precisar de um horário, escreve na
observação do pedido.

O modelo financeiro é de **conta corrente (fiado)**: o pedido confirmado entra no **saldo devedor** do
cliente, que paga depois via Pix (chave fixa, sem gateway). O dono lança os pagamentos manualmente.

Existe um **cartão fidelidade físico** (8 carimbos → 1 cookie grátis). O sistema não digitaliza o
cartão; apenas permite ao dono lançar um **crédito** no valor do cookie resgatado.

## Perfis de acesso

| Perfil | Quem | Resumo |
|---|---|---|
| `admin` | Só o dono | Produtos, estoque, pedidos em nome de clientes, pagamentos, créditos, calendário, métricas, contatos |
| `customer` | Qualquer pessoa cadastrada | Vitrine, carrinho com data por item, pedidos, saldo, PDF de pendências, envio de comprovante, dados pessoais |

## Arquitetura

```
Navegador (React no Netlify)
   │  1. login/cadastro ───────────────► Supabase Auth  (devolve JWT)
   │  2. chamadas com Authorization: Bearer <JWT>
   ▼
API ASP.NET Core (Render, Docker)
   │  valida o JWT (chaves públicas do Supabase)
   │  aplica regras de negócio e autorização
   ├──► Postgres do Supabase (EF Core / Npgsql)
   ├──► Supabase Storage (imagens, comprovantes)
   └──► SMTP (e-mail de comprovante ao dono, mensagens em lote)
```

- O repositório (monorepo) fica no GitHub. Netlify publica `src/front-end`; Render publica `src/back-end`.
- Cada `git push` na branch principal dispara o deploy das duas partes.

## Limitações conhecidas dos planos gratuitos

- **Render free:** a API "dorme" após inatividade; a primeira requisição pode levar alguns segundos.
- **Supabase free:** o projeto é pausado após ~1 semana sem uso; 500 MB de banco e 1 GB de arquivos; sem backup automático.
- **E-mail do Supabase Auth:** o SMTP padrão só envia para membros da organização. É **obrigatório** configurar SMTP próprio para o e-mail de confirmação de cadastro chegar aos clientes.

> Valores e políticas de planos mudam. Confirme nas páginas oficiais antes de cada decisão de infra.
