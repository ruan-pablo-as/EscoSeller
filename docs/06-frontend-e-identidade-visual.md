# 06 — Front-end e identidade visual

## Stack do front

| Uso | Escolha |
|---|---|
| Base | React + Vite + TypeScript (strict) |
| Rotas | React Router |
| Dados do servidor | TanStack Query (cache, retry no cold start do Render) |
| Formulários | React Hook Form + Zod |
| Base de componentes | **React Aria Components** (Adobe, Apache 2.0) — aprovada (D-32). Só comportamento e acessibilidade; todo o visual é nosso |
| Estilo | Tailwind CSS v4 consumindo os design tokens (CSS variables); estados do React Aria estilizados por atributo (`data-[pressed]:`, `data-[focus-visible]:`...). A paleta padrão do Tailwind é removida: só existem classes dos tokens |
| Fontes | Servidas pelo próprio site via Fontsource (licença OFL), sem chamadas ao Google Fonts (privacidade/LGPD) |
| Gráficos | Recharts (métricas) |
| Auth | `@supabase/auth-js` **apenas** para login, cadastro, sessão e recuperação de senha (`lib/authClient.ts`). Só o cliente de Auth: o front não tem como consultar tabelas (D-66) |
| Carrinho | Estado local persistido em `localStorage` (por usuário) |

Variáveis de ambiente do front (públicas por natureza, nunca segredos):
`VITE_API_URL`, `VITE_SUPABASE_URL`, `VITE_SUPABASE_PUBLISHABLE_KEY` (chave *publishable* do Supabase, nunca a *secret*),
`VITE_BRAND_NAME` (nome exibido) e `VITE_BRAND_ASSETS_URL` (URL pública do bucket `brand-assets`).

### Marca fora do repositório (D-35)
- Nenhuma imagem da marca é versionada. Logo, mascote e ícones são carregados de `VITE_BRAND_ASSETS_URL`
  (lista de arquivos em `docs/identidade-visual/README.md`).
- O nome da loja vem de `VITE_BRAND_NAME`; nenhum texto de interface escreve "Escobar Cookies" fixo no código.
- Sem essas variáveis (ex.: quem clonar o repo), o app usa um logo genérico de exemplo e o nome "Minha Loja".
- Um único módulo `lib/brand.ts` expõe `brand.name` e `brand.asset("logo-circular.webp")`; as peças usam só ele.
- Paleta e fontes continuam no código: sozinhas, não identificam a marca.

## Paleta (extraída das artes da marca)

Valores medidos nas artes originais da marca (arquivos privados, fora do git — ver `docs/identidade-visual/README.md`).

| Token | Hex | Origem na marca | Uso |
|---|---|---|---|
| `espresso` | `#24120B` | Fundo do cartão de visita, contornos | Texto principal (tema claro), fundo (tema escuro) |
| `espresso-soft` | `#2D1B12` | Fundo do cartão | Superfícies no tema escuro, barra de navegação |
| `cocoa` | `#693927` | Verso do cartão fidelidade | Botão primário, cabeçalhos de tabela |
| `rust` | `#854C37` | Sombras do terno/cookie | Hover do primário, links sobre creme |
| `terracotta` | `#B5654A` | Fundo do cartão QR | Destaques grandes, faixas, ilustrações (não para texto pequeno) |
| `biscuit` | `#D4AB87` | Carimbos do cartão | Bordas, divisórias, fundos de chip |
| `caramel` | `#C5946B` | Cookie | Estados selecionados, ícones |
| `gold` | `#E4A147` | "COOKIES", corrente dourada | CTA sobre fundo escuro, badges, foco |
| `cream` | `#FCF1DD` | Letras "ESCOBAR", rosto do mascote | Fundo principal (tema claro), texto no escuro |
| `blush` | `#F49D93` | Nariz/orelhas do mascote | Acento raro (ilustrações, estados vazios) |

Cores semânticas, harmonizadas com a paleta:

| Token | Tema claro | Tema escuro | Uso |
|---|---|---|---|
| `danger` | `#A8322A` (brick) | `blush` | Saldo devedor, erros, cancelar |
| `success` | `#476E34` (olive) | `#8DB36F` (olive-light) | Pago, confirmado |
| `warning` | `gold` | `gold` | Aguardando aprovação, sob encomenda |
| `info` | `rust` | `biscuit` | Mensagens neutras |

### Contraste (WCAG) — combinações aprovadas

| Texto / fundo | Razão aprox. | Uso permitido |
|---|---|---|
| `espresso` sobre `cream` | ~16:1 | Qualquer texto |
| `cream` sobre `cocoa` | ~8:1 | Botão primário, cabeçalhos |
| `cream` sobre `rust` | ~6:1 | Botão hover, chips |
| `espresso` sobre `gold` | ~8:1 | CTA dourado |
| `rust` sobre `cream` | ~6:1 | Links, texto secundário |
| `danger` / `success` sobre `cream` | ~5–6:1 | Valores e status |
| `terracotta` com texto branco/creme | ~4:1 | **Só texto grande (≥ 24 px ou ≥ 19 px bold)** |
| `gold` sobre `cream` | ~2:1 | **Nunca para texto** (só decoração e bordas) |
| Tema escuro: `cream` sobre `espresso` · `espresso` sobre `caramel`/`gold` · `olive-light`/`blush` sobre `espresso` | ~16:1 · ~7–8:1 · ~7–8:1 | Qualquer texto |

### Temas
- **Claro (padrão do cliente):** fundo `cream`, cartões em creme mais claro (`#FFF8EC`), texto `espresso`, primário `cocoa`.
- **Escuro (opcional / painel admin):** fundo `espresso`, superfícies `espresso-soft`, texto `cream`, primário `caramel`,
  destaque (`accent`) `gold`.
- Textura sutil de listras verticais (como nos cartões) pode ser usada em cabeçalhos/heróis.

## Design tokens (cores reutilizáveis)

Toda cor existe **uma única vez**, em `src/front-end/src/styles/tokens.css`. Nenhum componente usa hex, `rgb()`,
classe arbitrária (`bg-[#...]`) nem os primitivos `--brand-*` (que não mudam com o tema). O script
`npm run lint:colors` verifica `src/` e `.storybook/` e barra isso no CI. Cores nomeadas em valores arbitrários
(ex.: `text-[white]`) não são detectadas: ficam para a revisão.

Três camadas:

| Camada | Exemplo | Quem usa |
|---|---|---|
| 1. Marca (primitivos) | `--brand-cocoa: #693927` | Só o próprio `tokens.css` |
| 2. Semânticos | `--primary: var(--brand-cocoa)` | Componentes e páginas (via utilitários) |
| 3. Utilitários | `bg-primary`, `text-on-primary` (gerados pelo Tailwind em `globals.css`) | Componentes |

Tokens semânticos (são exatamente os de `tokens.css`):

| Grupo | Tokens |
|---|---|
| Superfícies e texto | `bg`, `surface`, `text`, `text-muted`, `border`, `border-subtle` |
| Ações | `primary`, `primary-hover`, `on-primary`, `accent`, `on-accent` |
| Estados | `danger`, `on-danger`, `success`, `on-success`, `warning`, `on-warning`, `info` |
| Outros | `highlight` (terracotta, só áreas grandes), `decor` (blush, ilustrações), `focus-ring`, `overlay` (fundo escurecido atrás dos diálogos) |

- `on-X` = cor de texto que contrasta com o fundo `X`.
- O tema escuro **redefine só os semânticos**; nenhum componente muda para suportar tema.
- Trocar uma cor da marca = alterar uma linha.
- Raios e sombra da marca ficam no `@theme` de `globals.css` (`rounded-control`, `rounded-card`, `shadow-stamp`);
  espaçamentos e tamanhos de fonte usam a escala padrão do Tailwind.
- A sombra "carimbada" e o efeito de botão pressionado usam a mesma variável, `--stamp-offset`: mudar uma muda a outra.

## Arquitetura de componentes ("peças de Tetris")

Objetivo: montar telas encaixando peças prontas, sem reescrever nada. Cada camada só importa das camadas
abaixo dela.

```
src/front-end/src/
├── styles/        tokens.css, globals.css                 ← base de tudo
├── components/
│   ├── ui/        peças genéricas (prontas): Button, ButtonLink, Link, Card, CardLink (o cartão inteiro é o link),
│   │              Badge, Alert, TextField, TextAreaField, NumberField (dinheiro e quantidades), Checkbox,
│   │              ConfirmDialog (confirmação; tom `danger` para ações destrutivas), Disclosure (seção recolhível),
│   │              EmptyState, SkeletonList (esqueleto das listas), LoadingMessage; Money (futura)
│   ├── form/      ligação com o React Hook Form (prontas): FormTextField, FormTextAreaField, FormNumberField,
│   │              FormCheckbox e showFieldErrorsFromApi (põe as mensagens da API nos campos). O foco vai ao primeiro
│   │              campo com erro, de validação ou vindo do servidor
│   └── layout/    CenteredPage, PageHeader (título da página, caminho de volta, selos e ações) (prontas)
├── features/      uma pasta por domínio, cada uma com index.ts público
│   ├── auth/      sessão (AuthProvider, useAuth), guardas de rota, formulários de entrada, cadastro e senha,
│   │              telas dos links de e-mail (ConfirmEmailPanel, ResetPasswordPanel)
│   ├── account/   MyProfileCard, ProfileForm, useMyProfile, RequireOwner
│   ├── shell/     CustomerLayout, AdminLayout, AdminNav, AppHeader, OwnerSwitch (moldura das áreas logadas)
│   ├── health/    ApiStatus, LiveApiStatus (servidor acordando / online)
│   ├── catalog/   ProductCard, ProductGrid, useProducts
│   ├── cart/      CartDrawer, CartLine, useCart
│   ├── orders/    OrderCard, OrderList, ApprovalBanner
│   ├── finance/   PixCard, BalanceCard, ReceiptUploadDialog
│   ├── admin-products/  lista, cadastro, página do produto (status, fotos, estoque, dados, exclusão) e produção da semana
│   └── admin-*/   pedidos, financeiro, calendário, métricas, clientes
├── pages/         só montam peças, sem lógica própria
├── lib/           brand, env, cx (classes), format (dinheiro, data, telefone), phone, apiClient, apiErrors, authClient
└── app/           rotas e providers (idioma, TanStack Query, sessão)
```

Regras:
1. **Direção única:** `pages → features → components → styles`. `ui` nunca importa de `features`; uma feature não
   importa o interior de outra (só o `index.ts` dela).
2. **Peças `ui` são burras:** recebem tudo por props, não buscam dados nem conhecem regra de negócio.
3. **Features conectam:** hooks de dados (TanStack Query) e componentes que juntam `ui` + dados.
4. **Páginas são listas de peças.** Exemplo da tela inicial do cliente:
   ```tsx
   <Page>
     <PixCard />
     <ContactCard />
     <BalanceCard />
     <ProductGrid />
   </Page>
   ```
   Reordenar a tela = mudar a ordem das linhas.
5. **Composição em vez de configuração:** preferir `children` e slots a dezenas de props booleanas.
6. **Variantes nomeadas** (`variant="primary" | "ghost"`, `size="sm" | "md"`) em vez de estilos soltos.
7. Cada peça tem nome em inglês, arquivo próprio, props tipadas e teste. Textos da interface ficam fora da
   peça `ui` (vêm por props).
8. **Catálogo visual: Storybook (MIT), aprovado (D-33).** Toda peça de `components/ui` e `components/layout` tem uma
   story (`*.stories.tsx` ao lado do componente) mostrando variantes, estados (desabilitado, carregando, erro) e os
   temas claro/escuro. Peças de `features` ganham story quando forem reutilizadas em mais de uma tela, com dados
   fictícios (nunca dados reais). Addon de acessibilidade (`@storybook/addon-a11y`) ligado.
   O Storybook é publicado em `/storybook/` no mesmo site do Netlify (D-45) e serve de vitrine do portfólio.

## Base de componentes (D-32) e alternativas avaliadas

Registro da comparação feita antes da decisão. Qualquer troca precisa de nova aprovação do dono e da licença
conferida na versão (RNF-06); versões "Pro"/pagas estão fora.

### Com Tailwind

| Opção | Como funciona | Prós | Contras |
|---|---|---|---|
| **shadcn/ui** (Radix ou Base UI + Tailwind), MIT | O código das peças é copiado para `components/ui` | As peças ficam no repo e são suas; tokens via CSS variables; acessível; ótimo para portfólio | Mais montagem no início; atualizações são manuais |
| **HeroUI** (ex-NextUI, React Aria + Tailwind), MIT | Dependência + plugin do Tailwind com tema próprio | Visual pronto e caprichado, acessível, animações | Menos controle sobre o interior das peças; tema segue o modelo dele |
| **DaisyUI**, MIT | Plugin do Tailwind com classes (`btn`, `card`, `badge`) | O mais rápido de usar; temas por CSS variables (encaixa direto nos tokens); leve | Só estilo: comportamento acessível de menus, dialogs e combos fica por sua conta |
| **Flowbite React**, MIT (o "Pro" é pago) | Dependência com componentes React estilizados em Tailwind | Muitos componentes prontos, inclusive datepicker | Visual genérico; parte do catálogo é paga |
| **Headless UI** ou **React Aria Components**, MIT / Apache 2.0 | Só comportamento e acessibilidade, sem estilo | Controle total do visual com Tailwind | Você estiliza tudo do zero (o shadcn/ui já faz isso por você) |

### Sem Tailwind

| Opção | Como funciona | Prós | Contras |
|---|---|---|---|
| **Mantine**, MIT | Dependência com sistema de estilo próprio | Muito completa (datas, calendário, notificações, formulários) | Tema e estilo próprios; customizar a fundo dá mais trabalho |
| **Chakra UI v3**, MIT | Dependência com tokens semânticos | Sistema de tokens forte | Grandes mudanças entre versões |
| **MUI (Material UI)**, MIT no núcleo | Dependência | A mais completa | Visual "Material" difícil de tirar; componentes avançados (MUI X Pro) pagos, conflita com RNF-06 |

**Decisão (D-32): React Aria Components + Tailwind com os nossos tokens.** O dono não quer o visual padrão do
shadcn/ui, que já parece genérico ("cara de IA"). React Aria traz só comportamento e acessibilidade, incluindo
DatePicker e Calendar com pt-BR (úteis para a data de recebimento e o calendário do admin). Todo o visual sai da
marca. Custa mais montagem, mas o design system próprio também vale como peça de portfólio.

Como aplicar:
- Cada peça de `components/ui` **envolve** um componente do React Aria (ex.: `Button` envolve `react-aria-components/Button`)
  e aplica só tokens semânticos. Páginas e features nunca importam `react-aria-components` diretamente.
- Locale `pt-BR` configurado uma vez no `I18nProvider` (`app/App.tsx` e preview do Storybook); o fuso
  `America/Sao_Paulo` fica nos formatadores de `lib/format.ts`.
- Os exemplos/starters estilizados da documentação do React Aria servem de referência de comportamento, **não** de visual:
  o estilo sempre vem da direção visual abaixo.

## Direção visual: evitar o "genérico"

O visual genérico vem dos padrões que todo mundo repete, não da biblioteca em si. Para a Escobar Cookies:

| Evitar (padrão genérico) | Usar (identidade da marca) |
|---|---|
| Fundo branco + cinzas neutros (zinc/slate) | Creme, cacau e espresso; cinza só como último recurso |
| Fonte Inter/system em tudo | Alfa Slab One nos títulos e valores, Nunito no corpo, Playfair itálico nas frases de efeito |
| Cards com borda fina de 1 px e sombra suave iguais | Cards com contorno grosso escuro (como as artes da marca), cantos bem arredondados, sombra "carimbada" deslocada |
| Badges em pílula cinza | Selos circulares inspirados nos carimbos do cartão fidelidade ("Esgotado", "Sob encomenda") |
| Ícones de linha fina genéricos sozinhos | Ícones mais grossos + o mascote nos estados vazios, erros e sucessos |
| Fundos chapados | Listras verticais sutis das artes em cabeçalhos e banners |
| Textos neutros ("Nenhum item encontrado") | Tom da marca nos vazios e sucessos ("Carrinho vazio. Uma oferta que você não pode recusar te espera.") |
| Gradientes roxo/azul, glassmorphism | Nada disso |

## Tipografia (fontes livres, servidas pelo próprio site, aproximando a marca)

| Papel | Fonte | Onde |
|---|---|---|
| Display | **Alfa Slab One** | Títulos grandes, valores de destaque (saldo) |
| UI / corpo | **Nunito** | Todo o resto; lembra o "COOKIES" arredondado |
| Tagline | **Playfair Display Italic** | Frases de efeito ("Uma oferta que você não pode recusar.") |

## Mascote e tom

- Logo com mascote em telas de login/vazio; versão "rosto expressivo" para estados de erro, "esgotado" e o
  item grátis da fidelidade.
- Tom bem-humorado ("por conta da família", "uma oferta que você não pode recusar") em textos curtos de
  vazio/sucesso; mensagens de erro e financeiras ficam claras e diretas.

## Telas

### Rotas e acesso
Caminhos em inglês (docs/12); os textos das telas em pt-BR.

| Rota | Tela | Quem acessa |
|---|---|---|
| `/` | Início: marca, "Entrar", "Criar conta" e status da API | Visitante (logado vai para `/shop`) |
| `/login` | Entrar | Visitante |
| `/sign-up` | Criar conta: nome, telefone com DDD, e-mail, senha e confirmação | Visitante |
| `/forgot-password` | Esqueci a senha | Visitante |
| `/auth/confirm` | Confirmar e-mail (link do e-mail de cadastro) | Qualquer um com o link |
| `/auth/reset-password` | Criar nova senha (link do e-mail de recuperação) | Qualquer um com o link |
| `/shop`, `/account` | Área do cliente: Comprar e Minha conta | Logado com cadastro de cliente |
| `/admin` | Painel do dono | Só o dono |
| `/admin/products`, `/admin/products/new` | Produtos e Novo produto (Fase 3) | Só o dono |
| `/admin/products/production` | Produção da semana (Fase 3) | Só o dono |
| `/admin/products/:productId` | Página do produto (Fase 3) | Só o dono |

- Rota logada sem sessão leva a `/login` e, depois de entrar, volta para onde a pessoa estava (só caminhos internos).
- **Links dos e-mails (D-67):** `/auth/confirm` e `/auth/reset-password` só usam o link quando a pessoa toca no
  botão ("Confirmar meu e-mail" / "Continuar"). Antivírus de e-mail abrem links sozinhos; sem o botão, eles
  gastariam o link de uso único antes da pessoa.
- **Links nunca deixam a pessoa logada (D-71):** depois de confirmar o e-mail, o site vai para `/login` com o aviso
  "E-mail confirmado! Entre com a sua senha.". Na recuperação, a tela mostra o e-mail da conta do link; depois de
  salvar, encerra todas as sessões da conta e vai para `/login` com "Senha alterada. Entre com a senha nova.".
- **Mensagens que não entregam contas:** "Esqueci a senha" responde igual exista ou não o e-mail, inclusive quando o
  Supabase limita os e-mails (doc 07).
- **Cabeçalho da área do cliente** mostra o nome da conta aberta.
- **Erros ao abrir a área do cliente:** conta sem cadastro de cliente (a API responde 403/404) mostra "Sua conta ainda
  não está pronta para comprar. Fale com a loja para liberar." e o botão "Sair"; sessão recusada (401) mostra "Sua
  sessão expirou. Entre de novo."; servidor fora do ar mostra "Tentar de novo". Se o perfil já carregou, uma falha ao
  atualizá-lo em segundo plano não tira a pessoa da página.
- O cadastro diz em uma linha para que servem nome, telefone e e-mail (doc 07) e termina com o aviso para conferir o
  e-mail, **inclusive o spam** (e-mail sem domínio próprio, D-21).
- **Cadastro fechado até a Fase 4 (D-72):** `/sign-up` continua no ar, mas o Supabase recusa o cadastro e o formulário
  mostra "O cadastro está fechado no momento.".

### Cliente (mobile-first, navegação inferior)
Abas: **Comprar** · **Meus pedidos** · **Minha conta** · **Sair**.

1. **Comprar (início)**, nesta ordem (CLI-03..08):
   Pix (QR + copia e cola com valor) → Contato WhatsApp → Saldo devedor + PDF + "Enviar comprovante" → Vitrine.
2. **Vitrine:** cartões (não tabela) com foto, nome, descrição truncada em 2 linhas com "ver mais",
   preço, disponibilidade, seletor de quantidade e data de recebimento → "Adicionar".
3. **Carrinho (gaveta/modal):** linhas produto + data + qtd, observação, total, "Confirmar pedido".
4. **Meus pedidos:** aguardando minha aprovação (destaque) · em aberto · pagos; editar/cancelar.
5. **Minha conta:** dados pessoais (nome e telefone; o e-mail aparece, mas não muda), alterar senha (pede a atual)
   e, na Fase 6, excluir conta (RN-19, D-68).
6. **Cadastro aguardando validação (RN-22, Fase 6, D-68):** enquanto a conta espera o dono validar o pré-cadastro, um aviso fixo no
   topo de **Comprar** diz que a loja precisa confirmar o cadastro antes do primeiro pedido, com o botão
   "Falar no WhatsApp para agilizar" (contato da loja, CLI-04). A vitrine aparece, mas "Adicionar" e
   "Confirmar pedido" ficam desabilitados com o mesmo motivo.

### Admin
Navegação lateral (desktop) / inferior (mobile): **Painel** · **Calendário** · **Pedidos** · **Produtos** ·
**Clientes** · **Financeiro** (pagamentos, créditos, fidelidade, comprovantes) · **Configurações**. Cada seção
entra no menu na fase dela; na Fase 3, só **Painel** e **Produtos**.
- **Produtos (Fase 3, ADM-01 a 05):**
  - **Lista:** cartões com a capa (ou "Sem foto"), código, preço, estoque e selos de status; os descontinuados ficam numa seção recolhida no
    fim (D-84). No topo, "Lançar produção" e "Novo produto".
  - **Novo produto:** nome, descrição, preço e "sob encomenda". Nasce como rascunho (D-78) e abre a página dele.
  - **Página do produto**, em cartões: **Status** (só as mudanças permitidas: rascunho → "Publicar na vitrine"; à
    venda → "Pausar" ou "Descontinuar"; pausado → "Voltar a vender" ou "Descontinuar"; descontinuado → "Reativar",
    com confirmação, D-79; sem foto, as mudanças que levam à vitrine ficam travadas, com o motivo, D-86) · **Fotos**
    (até 6, a primeira com o selo "Capa"; cada uma tem "Usar como capa", "Antes", "Depois" e "Excluir", com
    confirmação; "Enviar fotos" aceita várias de uma vez e as envia uma por uma, deixando de fora, com aviso, as que
    passam de 5 MB ou não cabem) · **Estoque** (estoque atual, correção pelo total contado, D-83, e histórico com "Mostrar
    mais"; produto sob encomenda não tem estoque, D-80) · **Dados do produto** · **Excluir** (só se nunca foi
    vendido, com confirmação; vendido no meio tempo, ele fica descontinuado e a tela avisa; se a conexão cair, a
    página busca o produto de novo e mostra se ele já foi excluído).
  - **Correção pelo total contado (D-83):** a tela guarda o estoque que mostrava quando a página abriu (ou depois da
    última resposta da correção) e o manda junto, mesmo que o estoque na tela mude no meio da contagem, como quando
    o celular é desbloqueado. Se ele mudou, nada é salvo, o total digitado é apagado e a tela pede para contar de novo.
  - **Página desatualizada (D-82):** salvar devolve a versão que a tela abriu; se o produto mudou em outra aba, a
    tela mostra o aviso da API e "Recarregar dados". Mudar o status na mesma página não apaga o que foi digitado nos
    dados. Se recarregar não funcionar, o aviso continua, com o que foi digitado e um "Tente de novo".
  - **Produção da semana:** todos os produtos com estoque numa tela só (D-81); sob encomenda e descontinuados ficam
    de fora. "Revisar e lançar" mostra o resumo (D-84) e grava tudo ou nada. Se a conexão cair, a tela busca o
    estoque de novo e pede para conferir antes de lançar de novo, porque lançar duas vezes soma duas vezes; enquanto
    o estoque não carregar, lançar fica bloqueado. Os avisos ficam junto do botão, para onde o foco volta.
- **Clientes** mostra no topo as contas novas aguardando validação, lado a lado com o pré-cadastro de mesmo telefone
  (nome digitado, e-mail da conta, nome do pré-cadastro, saldo), com **Ligar** e **Outra pessoa** (ADM-22).
- **Dono também é cliente (D-64):** o login do dono vê um atalho fixo para alternar entre **Área do cliente** e
  **Painel do dono**, sem sair da conta. O atalho só aparece para o dono.

## Regras de UI

- Valores sempre `R$ 1.234,56`; datas `dd/MM/yyyy` e dia da semana no calendário/carrinho.
- **Pix (RN-14):** o `PixCard` sempre mostra, logo abaixo do QR, o aviso "Antes de pagar, confira no app do seu banco
  se o recebedor é {nome do titular}", com ícone de escudo e em destaque (`warning`). Não é removível nem colapsável.
- **Saldo (RN-10):** a API devolve `balance` com sinal. Negativo → "Saldo devedor: R$ 27,50" em `danger`
  (sem sinal de menos); zero → "Tudo em dia"; positivo → "Crédito disponível: R$ 5,00" em `success`.
- **Status do produto (RN-01):** `inactive` aparece esmaecido com o selo "Sem previsão de retorno" e sem
  seletor de quantidade; esgotado mostra "Esgotado"; `draft` e `discontinued` só existem no painel do dono.
- **Aviso de contato (CLI-17, RN-18):** ao escolher dia restrito (padrão: seg, sáb, dom) ou produto sob
  encomenda, mostrar um aviso em `warning` junto à linha do carrinho — ex.: "Para receber nesse dia,
  fale comigo no WhatsApp para garantir." — com botão do WhatsApp. Não bloquear o pedido. Produtos sob
  encomenda exibem o selo "Sob encomenda" na vitrine.
- Estados de carregamento explícitos (o Render pode levar segundos para acordar) e esqueleto nas listas.
- Ações destrutivas (cancelar pedido, excluir produto) pedem confirmação.
- Front nunca calcula saldo ou aplica regra de negócio: exibe o que a API devolve (pode pré-validar UX).
