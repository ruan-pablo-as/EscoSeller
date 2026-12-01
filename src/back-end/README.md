# EscoSeller — back-end

ASP.NET Core (.NET 10) in layers. See `docs/05-arquitetura-backend.md` and `docs/12-padroes-de-codigo.md`.

```bash
dotnet build
dotnet test
dotnet run --project EscoSeller.WebApi     # http://localhost:5080/api/health
```

| Project | Responsibility | References |
|---|---|---|
| `EscoSeller.Domain` | Entities, enums, pure business rules | — |
| `EscoSeller.Application` | Use cases, DTOs, validation, ports (interfaces) | Domain |
| `EscoSeller.Infra.Data` | EF Core, migrations, repositories | Application, Domain |
| `EscoSeller.Infra.ExternalServices` | Supabase Storage, SMTP | Application |
| `EscoSeller.Infra.Artifacts` | PDF, Pix BR Code/QR, images | Application |
| `EscoSeller.WebApi` | Endpoints, auth, CORS, DI (composition root) | all |

- Shared build settings: `Directory.Build.props` (warnings are errors). Package versions: `Directory.Packages.props`
  (only free, permissive licenses — RNF-06).
- Tests use xUnit v3 on Microsoft.Testing.Platform (enabled in `global.json`). The dependency tests in
  `Domain.Tests` and `Application.Tests` enforce the layer rules of docs/05.
- Docker image: `docker build -t escoseller-api .` (build context = this folder).
