# EscoSeller

🇺🇸 [Read in English](README.md)

Sistema de vendas para um pequeno negócio de cookies: vitrine e pedidos para clientes, controle de saldo via Pix
e painel do dono com produtos, estoque, pagamentos, créditos, calendário de produção e métricas.

**Status:** Fase 2 (autenticação e conta) concluída — login, recuperação de senha e "Minha conta" em produção,
sobre o modelo de dados da Fase 1. O cadastro fica fechado até a vitrine abrir (Fase 4). Em andamento: catálogo de
produtos do dono (Fase 3).

## Stack
React + Vite + TypeScript, React Aria Components, Tailwind, Storybook (Netlify) · ASP.NET Core .NET 10 (Render) ·
Supabase (Postgres, Auth, Storage).

## Como rodar

Requisitos: Node 26 (versão em `src/front-end/.nvmrc`), .NET 10 SDK e Docker Desktop (os testes do back-end sobem um
PostgreSQL em contêiner).

```bash
cd src/front-end
npm install
npm run dev          # app: http://localhost:5173
npm run storybook    # catálogo de peças: http://localhost:6006
npm run check        # lint + cores + tipos + testes
```

```bash
cd src/back-end
dotnet test
dotnet run --project EscoSeller.WebApi   # http://localhost:5080/api/health
```

## Documentação
- Visão geral e índice da documentação: [CLAUDE.md](CLAUDE.md)
- Documentos detalhados: [docs/](docs/) — requisitos, regras de negócio, modelo de dados, arquitetura, padrões de código
- Roadmap: [docs/09-roadmap.md](docs/09-roadmap.md)
- Decisões e pendências: [docs/11-decisoes-e-pendencias.md](docs/11-decisoes-e-pendencias.md)

## Licença
Código sob [Apache License 2.0](LICENSE). O nome **Escobar Cookies**, o logo, o mascote e demais artes da marca
**não** estão incluídos nesta licença e não fazem parte deste repositório. Todos os direitos reservados.

Resumo da Apache 2.0 (apenas informativo; o texto em inglês do arquivo [LICENSE](LICENSE) é o que vale):

| Você pode | Você deve | Você não pode |
|---|---|---|
| Usar, copiar, modificar e distribuir o código, inclusive em projetos comerciais e fechados | Manter os avisos de licença e de autoria (`LICENSE` e `NOTICE`) | Usar a marca, o nome ou o logo (seção 6 da licença) |
| Sublicenciar suas próprias alterações | Indicar nos arquivos alterados que eles foram modificados | Responsabilizar os autores: o código é fornecido "no estado em que se encontra", sem garantias |
Problemas de segurança: veja [SECURITY.md](SECURITY.md).
