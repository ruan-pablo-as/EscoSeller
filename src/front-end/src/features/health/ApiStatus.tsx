import { Badge, type BadgeTone } from '../../components/ui'
import type { ApiHealth } from './useApiHealth'

export interface ApiStatusProps {
  status: ApiHealth
}

const badgeByStatus: Record<ApiHealth, { tone: BadgeTone; text: string }> = {
  'not-configured': { tone: 'neutral', text: 'API não configurada' },
  checking: { tone: 'neutral', text: 'Conectando…' },
  'waking-up': { tone: 'warning', text: 'Acordando o servidor…' },
  online: { tone: 'success', text: 'API online' },
  offline: { tone: 'danger', text: 'API indisponível' },
}

export function ApiStatus({ status }: ApiStatusProps) {
  const { tone, text } = badgeByStatus[status]
  return (
    <p role="status" className="m-0">
      <Badge tone={tone}>{text}</Badge>
    </p>
  )
}
