# Identidade visual — arquivos privados

As artes da Escobar Cookies (logo, mascote, cartões) **não fazem parte do repositório** e **não estão cobertas pela
licença do código** (D-35, D-36). Todos os direitos reservados.

## Onde ficam

| Uso | Local |
|---|---|
| Originais e backup | Armazenamento pessoal do dono (ex.: Google Drive), privado |
| Cópia local para desenvolvimento | Esta pasta, na máquina do dono — ignorada pelo git (ver `.gitignore`) |
| Versões servidas no site | Bucket público `brand-assets` do Supabase Storage, lido pelo front via `VITE_BRAND_ASSETS_URL` |

## Arquivos esperados no bucket `brand-assets`

| Arquivo | Uso |
|---|---|
| `logo-circular.webp` | Cabeçalho, login, PDF |
| `logo-texto.webp` | Cabeçalho largo (desktop) |
| `mascote.webp` | Estados vazios, sucesso |
| `mascote-expressao-rosto.webp` | Erro, esgotado, item grátis da fidelidade |
| `favicon.png`, `icon-192.png`, `icon-512.png` | Ícones do navegador e do app |

## Quem clona o repositório

O front usa um logo genérico de exemplo (`src/front-end/public/placeholder-logo.svg`) quando `VITE_BRAND_ASSETS_URL`
não está configurada. Use a sua própria marca.
