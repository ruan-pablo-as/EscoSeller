import { withoutTrailingSlash } from './url'

// The brand artwork is not in the repository (D-35): it is served from an external bucket.
// Without the environment variables (e.g. someone who cloned the repo), a generic placeholder is used.
const DEFAULT_BRAND_NAME = 'Minha Loja'
const PLACEHOLDER_LOGO_PATH = '/placeholder-logo.svg'

export type BrandAsset =
  | 'logo-circular.webp'
  | 'logo-texto.webp'
  | 'mascote.webp'
  | 'mascote-expressao-rosto.webp'

interface BrandSettings {
  name?: string
  assetsUrl?: string
}

export function createBrand(settings: BrandSettings) {
  const name = settings.name?.trim() || DEFAULT_BRAND_NAME
  const assetsUrl = withoutTrailingSlash(settings.assetsUrl?.trim() ?? '')
  const hasAssets = assetsUrl !== ''

  function asset(file: BrandAsset): string {
    return hasAssets ? `${assetsUrl}/${file}` : PLACEHOLDER_LOGO_PATH
  }

  return { name, asset }
}

export const brand = createBrand({
  name: import.meta.env.VITE_BRAND_NAME,
  assetsUrl: import.meta.env.VITE_BRAND_ASSETS_URL,
})
