import { authClient } from './authClient'
import { env } from './env'

const NO_CONTENT = 204

/** A ProblemDetails answer of the API (docs/05), with messages in pt-BR. */
export interface ApiProblem {
  title?: string
  detail?: string
  errors?: Record<string, string[]>
}

export class ApiError extends Error {
  readonly status: number
  readonly problem: ApiProblem

  constructor(status: number, problem: ApiProblem) {
    super(problem.detail ?? problem.title ?? `A API respondeu ${status}.`)
    this.name = 'ApiError'
    this.status = status
    this.problem = problem
  }

  /** The first message for a field, e.g. fieldError('phone'). */
  fieldError(field: string): string | undefined {
    return this.problem.errors?.[field]?.[0]
  }
}

export interface ApiRequest {
  method?: 'GET' | 'POST' | 'PUT' | 'DELETE'
  body?: unknown
  /** Sent as it is instead of a JSON body, such as a photo. */
  file?: Blob
}

/**
 * Calls our API with the access token of the current login. Throws ApiError when the answer is not a success.
 * An answer without content (204), such as the one of a stock recount, gives undefined: call it as callApi<void>.
 *
 * The token is read at the moment of the call because getSession() renews it when it is about to expire: a tab
 * left in the background does not renew it by itself, and an old token would get a 401.
 */
export async function callApi<T>(path: string, { method = 'GET', body, file }: ApiRequest = {}): Promise<T> {
  const headers: Record<string, string> = {}
  const { data } = await authClient.getSession()
  if (data.session) {
    headers.Authorization = `Bearer ${data.session.access_token}`
  }
  let requestBody: BodyInit | undefined
  if (file) {
    headers['Content-Type'] = file.type || 'application/octet-stream'
    requestBody = file
  } else if (body !== undefined) {
    headers['Content-Type'] = 'application/json'
    requestBody = JSON.stringify(body)
  }

  const response = await fetch(`${env.apiUrl}${path}`, { method, headers, body: requestBody })

  if (!response.ok) {
    throw new ApiError(response.status, await readProblem(response))
  }

  if (response.status === NO_CONTENT) {
    return undefined as T
  }

  return (await response.json()) as T
}

async function readProblem(response: Response): Promise<ApiProblem> {
  try {
    return (await response.json()) as ApiProblem
  } catch {
    return {}
  }
}
