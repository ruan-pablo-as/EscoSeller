import { env } from '../../lib/env'
import { ApiStatus } from './ApiStatus'
import { useApiHealth } from './useApiHealth'

/** Checks the API as soon as the page opens, which also wakes the server up early (free plan, docs/08). */
export function LiveApiStatus() {
  const health = useApiHealth(env.apiUrl)
  return <ApiStatus status={health} />
}
