import { ButtonLink, Card } from '../components/ui'
import { LiveApiStatus } from '../features/health'
import { brand } from '../lib/brand'

/** The entry page for whoever is not logged in. */
export function LandingPage() {
  return (
    <main className="mx-auto flex max-w-md flex-col items-center gap-6 px-5 py-10 text-center">
      <img src={brand.asset('logo-circular.webp')} alt={brand.name} width={160} height={160} />
      <h1 className="m-0 font-display text-4xl leading-tight">{brand.name}</h1>
      <p className="m-0 font-tagline text-xl italic text-text-muted">Uma oferta que você não pode recusar.</p>
      <Card className="flex w-full flex-col gap-3">
        <ButtonLink href="/login">Entrar</ButtonLink>
        <ButtonLink href="/sign-up" variant="secondary">
          Criar conta
        </ButtonLink>
      </Card>
      <LiveApiStatus />
    </main>
  )
}
