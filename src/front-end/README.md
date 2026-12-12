# EscoSeller — front-end

React + Vite + TypeScript, React Aria Components, Tailwind CSS, Storybook.
See `docs/06-frontend-e-identidade-visual.md` (pieces, tokens) and `docs/12-padroes-de-codigo.md` (readability).

```bash
npm install
cp .env.example .env.local   # optional
npm run dev                  # app at http://localhost:5173
npm run storybook            # component catalog at http://localhost:6006
npm run check                # lint + colors + typecheck + tests
```

## Structure ("Tetris pieces")

```
src/
├── styles/       tokens.css (the only place with raw colors), globals.css
├── components/
│   ├── ui/       generic pieces: Button, ButtonLink, Link, Card, Badge, Alert, TextField, LoadingMessage
│   │             (+ .stories.tsx and .test.tsx)
│   ├── form/     React Hook Form bindings: FormTextField
│   └── layout/   page frames: CenteredPage
├── features/     one folder per domain (auth, account, shell, health), public API in index.ts
├── pages/        only compose pieces
├── lib/          brand, env, cx (class names), url, formatters, phone, apiClient, authClient
└── app/          providers and routes
```

Imports only go downwards: `pages → features → components → styles`.
