# EscoSeller

🇧🇷 [Leia em português](README.pt-BR.md)

Sales system for a small cookie business: a storefront and ordering flow for customers, balance tracking with Pix
payments, and an owner dashboard for products, stock, payments, credits, a production calendar and metrics.

**Status:** Phase 2 (authentication and account) complete — login, password recovery and "My account" in
production, on top of the Phase 1 data model. Sign-up stays closed until the storefront opens (Phase 4). In
progress: the owner's product catalog (Phase 3).

## Stack
React + Vite + TypeScript, React Aria Components, Tailwind, Storybook (Netlify) · ASP.NET Core .NET 10 (Render) ·
Supabase (Postgres, Auth, Storage).

## Quick start

Requirements: Node 26 (version in `src/front-end/.nvmrc`), .NET 10 SDK and Docker Desktop (the back-end tests start a
PostgreSQL container).

```bash
cd src/front-end
npm install
npm run dev          # app: http://localhost:5173
npm run storybook    # component catalog: http://localhost:6006
npm run check        # lint + colors + types + tests
```

```bash
cd src/back-end
dotnet test
dotnet run --project EscoSeller.WebApi   # http://localhost:5080/api/health
```

## Documentation (in Portuguese)
- Overview and documentation index: [CLAUDE.md](CLAUDE.md)
- Detailed documents: [docs/](docs/) — requirements, business rules, data model, architecture, code standards
- Roadmap: [docs/09-roadmap.md](docs/09-roadmap.md)
- Decisions and open questions: [docs/11-decisoes-e-pendencias.md](docs/11-decisoes-e-pendencias.md)

## License
Code licensed under the [Apache License 2.0](LICENSE). The **Escobar Cookies** name, logo, mascot and other brand
artwork are **not** covered by this license and are not part of this repository. All rights reserved.

Summary of Apache 2.0 (informational only; the [LICENSE](LICENSE) file is what applies):

| You may | You must | You may not |
|---|---|---|
| Use, copy, modify and distribute the code, including in commercial and closed-source projects | Keep the license and attribution notices (`LICENSE` and `NOTICE`) | Use the brand, name or logo (section 6 of the license) |
| Sublicense your own changes | State in modified files that they were changed | Hold the authors liable: the code is provided "as is", without warranties |
Security issues: see [SECURITY.md](SECURITY.md).
