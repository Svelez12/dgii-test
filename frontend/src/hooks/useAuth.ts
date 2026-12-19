import {useCallback, useEffect, useState} from 'react'
import {setUnauthorizedHandler} from '../services/apiClient'
import {checkSession, loginRequest, logoutRequest, registerRequest} from '../services/authService'
import type {AuthReason, AuthState, LoginRequest, RegisterRequest} from '../types/auth'

export default function useAuth() {
  const [auth, setAuth] = useState<AuthState>({
    checked: false,
    user: '',
    reason: ''
  })

  const clearSession = useCallback((reason: AuthReason = '') => {
    setAuth({checked: true, user: '', reason})
  }, [])

  useEffect(() => {
    setUnauthorizedHandler(() => clearSession('expired'))
    let active = true

    checkSession().then(user => {
      if (active) {
        setAuth({checked: true, user, reason: ''})
      }
    })

    return () => {
      active = false
      setUnauthorizedHandler(null)
    }
  }, [clearSession])

  const login = useCallback(async (credentials: LoginRequest) => {
    const data = await loginRequest(credentials)
    setAuth({checked: true, user: data.usuario || credentials.email, reason: ''})
    return data
  }, [])

  const register = useCallback(async (payload: RegisterRequest) => {
    await registerRequest(payload)
    const data = await loginRequest({email: payload.email, password: payload.password})
    setAuth({checked: true, user: data.usuario || payload.email, reason: ''})
    return data
  }, [])

  const logout = useCallback(async () => {
    try {
      await logoutRequest()
    } finally {
      clearSession('')
    }
  }, [clearSession])

  return {auth, login, register, logout}
}
