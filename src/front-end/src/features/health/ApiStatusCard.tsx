import { Card, CardTitle } from '../../components/ui'
import { env } from '../../lib/env'
import { ApiStatus } from './ApiStatus'
import { useApiHealth } from './useApiHealth'

export function ApiStatusCard() {
  const health = useApiHealth(env.apiUrl)

  return (
    <Card className="w-full text-left">
      <CardTitle>Status do sistema</CardTitle>
      <ApiStatus status={health} />
    </Card>
  )
}
