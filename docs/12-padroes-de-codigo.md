# 12 — Padrões de código e legibilidade

**Objetivo:** um dev **júnior+** que nunca viu o projeto entende o que um trecho faz **lendo só o código**,
sem depender de comentários. Este doc vale para quem escreve (agentes `backend-dotnet`, `frontend-react`,
`qa-tester`, `database-architect`) e é o checklist do `code-reviewer`.

## 1. Princípios

1. **O nome conta a história.** Variáveis, funções, classes e componentes dizem *o quê* e *para quê*.
   Se precisou de um comentário para explicar *o que* o código faz, renomeie ou extraia uma função.
2. **Uma coisa por vez.** Cada função faz uma coisa, num só nível de abstração. Cada arquivo tem uma responsabilidade.
3. **Simples antes de esperto.** Prefira o código óbvio ao curto. Nada de truques que exigem "parar para decifrar".
4. **Sem robustez desnecessária.** Não crie abstração, parâmetro ou camada "para o futuro" (YAGNI). Três casos
   parecidos justificam extrair; dois, normalmente não.
5. **Consistência.** O mesmo problema resolvido do mesmo jeito em todo o projeto. Copie o padrão que já existe.
6. **Sem código morto.** Nada comentado, nada sem uso, nenhuma dependência sobrando.

## 2. Comentários

| Permitido | Proibido |
|---|---|
| **Por quê** de uma decisão não óbvia (restrição externa, regra de negócio, limitação de biblioteca) | Explicar **o quê** o código faz (`// soma os itens`) |
| Referência curta a uma regra quando ela não está no nome (`// RN-18`) | Código comentado |
| Resumo de uma linha em tipos/funções públicas quando o nome não basta | Comentário que repete o nome (`/// Gets the name`) |
| `TODO` com ID de requisito/pendência (`TODO(ADM-08)`) | `TODO` solto, sem dono nem contexto |

Teste rápido: **apague o comentário. O código ainda é claro?** Se não, o problema é o código.

## 3. Nomes

- Código em **inglês**, usando sempre os termos do glossário abaixo (o mesmo nome em banco, back-end e front).
- Sem abreviações (`qty`, `cust`, `ord`) — exceto as universais (`id`, `url`, `api`, `pdf`).
- **Booleanos** começam com `is`, `has`, `can`, `should` e são afirmativos (`isActive`, não `isNotInactive`).
- **Funções e métodos** são verbos (`confirmOrder`, `CalculateBalance`); **tipos e componentes** são substantivos
  (`OrderCard`, `PaymentReceipt`).
- **Números e textos "mágicos"** viram constantes com nome (`MAX_ATTEMPTS`, `ReceiptRetentionDays = 90`).
- Nome de **coleção no plural** (`orders`), item no singular (`order`).

### Glossário (pt-BR → código)

| Termo do negócio | Nome no código |
|---|---|
| Cliente | `Customer` |
| Dono / administrador | `Owner` (perfil `admin`) |
| Produto · Foto do produto · Capa | `Product` · `ProductImage` · `IsCover` (a primeira, `SortOrder` 0) |
| Estoque · Movimentação de estoque | `StockQuantity` · `StockMovement` |
| Rascunho (produto ainda não publicado) | `Draft` |
| Esgotado | `IsSoldOut` |
| Produção da semana · Correção de estoque | `Production` · `Adjustment` |
| Correção pelo total contado (D-83) | `Recount`: o caso de uso `AdjustStock` grava um `StockMovement` de motivo `Adjustment` |
| Sob encomenda | `MadeToOrder` |
| Pedido · Item do pedido | `Order` · `OrderItem` |
| Data de recebimento | `DeliveryDate` |
| Observação do pedido | `Notes` |
| Aguardando aprovação do cliente | `AwaitingCustomerApproval` |
| Saldo (negativo = deve) | `Balance` |
| Pagamento · Forma de pagamento | `Payment` · `PaymentMethod` |
| Crédito · Fidelidade | `Credit` · `Loyalty` |
| Comprovante Pix | `PaymentReceipt` |
| Dia restrito | `RestrictedWeekday` |
| Exige contato do dono | `RequiresOwnerContact` |
| Configurações da loja | `StoreSettings` |
| Pré-cadastro (cliente sem conta) | `Customer` com `AuthUserId` vazio |
| Aguardando validação do pré-cadastro | `AwaitingLinkReview` |
| Login (conta do Supabase Auth) · id do login | `AuthUser` · `AuthUserId` (o `sub` do token) |
| O que o login pode acessar (dono e/ou cliente) | `UserAccess` |
| Meus dados (perfil do cliente logado) | `MyProfile` |
| Área do cliente · Painel do dono | `CustomerLayout` (`/shop`) · `AdminLayout` (`/admin`) |

## 4. Tamanho e forma (heurísticas)

Não são leis; passar do limite pede uma boa razão.

| Item | Limite de referência |
|---|---|
| Método C# / função TS | ~25 linhas |
| Componente React | ~120 linhas (JSX incluído) |
| Parâmetros de uma função | até 3; mais que isso → um objeto/record com nome |
| Aninhamento (`if`/`for` dentro de `if`/`for`) | até 2 níveis; use **retorno antecipado** (`guard clause`) |

- Uma expressão por linha quando ela tem significado próprio: dê nome aos resultados intermediários.
- Proibido **ternário aninhado**.

## 5. C# (back-end)

- `namespace` em arquivo (`namespace X;`) — o build falha se não for (IDE0161); um tipo público por arquivo,
  nome do arquivo = nome do tipo.
- `var` só quando o tipo é óbvio pela linha (`var order = new Order(...)`).
- Métodos assíncronos terminam em `Async` e recebem `CancellationToken` quando fazem I/O.
- LINQ legível: um operador por linha; mais de 3 operadores encadeados → quebre em etapas com nome.
- *Pattern matching* e expressões compactas só quando deixam o código **mais** claro para quem está começando.
- Regra de negócio violada → exceção de domínio com **mensagem clara** (pt-BR para o usuário final).
- DTOs como `record`; entidades protegem o próprio estado (sem `set` público para campos com regra).
- Evite `!` (null-forgiving); trate o nulo ou modele para ele não existir.
- Os avisos do compilador são erros (`TreatWarningsAsErrors`): não silencie um aviso sem justificar no código.

## 6. TypeScript / React (front-end)

- Componentes como funções nomeadas; props tipadas com `interface`; sem `any`.
- Hooks começam com `use` e ficam em `features/*`; efeitos (`useEffect`) pequenos, com a lógica extraída para
  funções com nome.
- Peças `ui` não buscam dados nem conhecem regra de negócio (doc 06).
- Classes do Tailwind agrupadas em **constantes com nome de intenção** (`focusRing`, `pressedEffect`,
  `disabledState`) e combinadas com `cx(...)` (`lib/cx.ts`), em vez de uma string gigante.
- Textos da interface em pt-BR; nomes no código em inglês.

## 7. Testes

- O teste é **documentação executável**: lendo só o nome, sabe-se a regra.
  - C#: `Metodo_Cenario_Resultado` com a regra quando houver (`ConfirmOrder_WhenStockIsInsufficient_Fails_RN06`).
  - TS: `it('shows "Esgotado" when stock is zero')`.
- Estrutura **Arrange / Act / Assert** separada por linha em branco; um comportamento por teste.
- Dados fictícios e com significado (`unitPrice: 3.50`, não `x: 1`).
- Sem lógica (`if`, `for`) dentro do teste; prefira testes parametrizados.

## 8. Revisão

Toda tarefa de código termina com:
1. as verificações do lado alterado (`npm run check && npm run build` no front; `dotnet build && dotnet test` no back-end);
2. revisão do agente **`code-reviewer`** (este doc + aderência aos docs do projeto);
3. revisão do **`security-reviewer`** quando a mudança tocar autenticação, autorização, dados pessoais, uploads ou dinheiro.
