import { ApiStatusCard } from '../features/health'
import { brand } from '../lib/brand'

/** Phase 0 placeholder page: shows the brand and whether the API is reachable. */
export function HomePage() {
  return (
    <main className="mx-auto flex max-w-md flex-col items-center gap-6 px-5 py-10 text-center">
      <img src={brand.asset('logo-circular.webp')} alt={brand.name} width={160} height={160} />
      <h1 className="m-0 font-display text-4xl leading-tight">{brand.name}</h1>
      <p className="m-0 font-tagline text-xl italic text-text-muted">Em breve, uma oferta que você não pode recusar.</p>
      <ApiStatusCard />
    </main>
  )
}
