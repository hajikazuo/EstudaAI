const baseUrl = (import.meta.env.VITE_API_BASE_URL || '/api').replace(/\/+$/, '')

export class ApiError extends Error {
  readonly status: number

  constructor(status: number, message: string) {
    super(message)
    this.name = 'ApiError'
    this.status = status
  }
}

export async function apiRequest<T>(
  path: string,
  options: RequestInit = {},
): Promise<T> {
  const headers = new Headers(options.headers)
  headers.set('Accept', 'application/json')

  if (typeof options.body === 'string' && !headers.has('Content-Type')) {
    headers.set('Content-Type', 'application/json')
  }

  const response = await fetch(baseUrl + path, { ...options, headers })

  if (!response.ok) {
    const contentType = response.headers.get('content-type') ?? ''
    const fallback = 'A API retornou o erro HTTP ' + response.status + '.'
    const message = contentType.includes('text/plain') && response.status < 500
      ? await response.text()
      : fallback
    throw new ApiError(response.status, message || fallback)
  }

  return (await response.json()) as T
}

