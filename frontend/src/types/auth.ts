export interface LoginRequest {
  email: string
  password: string
}

export interface RegisterRequest {
  email: string
  firstName: string
  lastName: string
  password: string
}

export interface LoginResponse {
  token: string
  accessToken: string
  refreshToken: string
  expiraEn: string
  usuario: string
}

export interface SessionInfo {
  usuario: string
}

export type AuthReason = '' | 'expired'

export interface AuthState {
  checked: boolean
  user: string
  reason: AuthReason
}
