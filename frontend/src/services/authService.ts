import type {LoginRequest, LoginResponse, RegisterRequest, SessionInfo} from '../types/auth'
import {ApiError, apiRequest} from './apiClient'

export async function checkSession(): Promise<string> {
  try {
    const data = await apiRequest<SessionInfo>('auth/me')
    return data.usuario || ''
  } catch {
    return ''
  }
}

export async function loginRequest(credentials: LoginRequest): Promise<LoginResponse> {
  try {
    return await apiRequest<LoginResponse>('auth/login', {
      method: 'POST',
      headers: {'Content-Type': 'application/json'},
      body: JSON.stringify(credentials)
    })
  } catch (error) {
    if (error instanceof ApiError) {
      if (error.status === 401) {
        throw new Error('Usuario o contraseña incorrectos.')
      }
      if (error.status === 429) {
        throw error
      }
      throw new Error('No se pudo iniciar sesión (HTTP ' + error.status + ').')
    }
    throw error
  }
}

export async function registerRequest(payload: RegisterRequest): Promise<void> {
  try {
    await apiRequest<{id: string}>('auth/register', {
      method: 'POST',
      headers: {'Content-Type': 'application/json'},
      body: JSON.stringify(payload)
    })
  } catch (error) {
    if (error instanceof ApiError) {
      if (error.status === 409) {
        throw new Error('Ya existe una cuenta con ese correo.')
      }
      if (error.status === 400) {
        throw new Error('Revisa los datos ingresados (contraseña mínimo 8 caracteres).')
      }
      if (error.status === 429) {
        throw error
      }
      throw new Error('No se pudo crear la cuenta (HTTP ' + error.status + ').')
    }
    throw error
  }
}

export async function logoutRequest(): Promise<void> {
  try {
    await apiRequest<void>('auth/logout', {method: 'POST'})
  } catch {
    // Clearing local UI state still proceeds if network fails.
  }
}
