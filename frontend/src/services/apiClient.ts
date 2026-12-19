export class ApiError extends Error {
  constructor(
    public readonly status: number,
    message: string
  ) {
    super(message)
    this.name = 'ApiError'
  }
}

type UnauthorizedHandler = () => void
let onUnauthorized: UnauthorizedHandler | null = null
let refreshInFlight: Promise<boolean> | null = null

export function setUnauthorizedHandler(handler: UnauthorizedHandler | null): void {
  onUnauthorized = handler
}

async function tryRefreshSession(): Promise<boolean> {
  if (!refreshInFlight) {
    refreshInFlight = fetch('/api/auth/refresh', {
      method: 'POST',
      credentials: 'same-origin'
    })
      .then(res => res.ok)
      .catch(() => false)
      .finally(() => {
        refreshInFlight = null
      })
  }
  return refreshInFlight
}

const AUTH_PATHS = new Set(['auth/login', 'auth/register', 'auth/refresh', 'auth/logout'])

export async function apiRequest<T>(path: string, init: RequestInit = {}, allowRefresh = true): Promise<T> {
  const response = await fetch('/api/' + path, {
    credentials: 'same-origin',
    ...init
  })

  if (response.status === 401 && allowRefresh && !AUTH_PATHS.has(path)) {
    const refreshed = await tryRefreshSession()
    if (refreshed) {
      return apiRequest<T>(path, init, false)
    }
    if (path !== 'auth/me') {
      onUnauthorized?.()
    }
    throw new ApiError(401, 'No autorizado.')
  }

  if (response.status === 401) {
    if (path !== 'auth/login' && path !== 'auth/me' && path !== 'auth/register') {
      onUnauthorized?.()
    }
    throw new ApiError(401, 'No autorizado.')
  }

  if (response.status === 429) {
    throw new ApiError(429, 'Demasiados intentos. Espera un momento e intenta de nuevo.')
  }

  if (!response.ok) {
    throw new ApiError(response.status, 'HTTP ' + response.status)
  }

  if (response.status === 204) {
    return undefined as T
  }

  return (await response.json()) as T
}
