import {useState, type FormEvent} from 'react'
import Header from '../components/Header'
import type {AuthReason, LoginRequest, RegisterRequest} from '../types/auth'

export interface LoginPageProps {
  reason: AuthReason
  onLogin: (credentials: LoginRequest) => Promise<unknown>
  onRegister: (payload: RegisterRequest) => Promise<unknown>
}

export default function LoginPage({reason, onLogin, onRegister}: LoginPageProps) {
  const [mode, setMode] = useState<'login' | 'register'>('login')
  const [usuario, setUsuario] = useState('')
  const [firstName, setFirstName] = useState('')
  const [lastName, setLastName] = useState('')
  const [clave, setClave] = useState('')
  const [error, setError] = useState(
    reason === 'expired' ? 'Tu sesión expiró. Vuelve a iniciar sesión.' : ''
  )
  const [loading, setLoading] = useState(false)

  async function onSubmit(e: FormEvent<HTMLFormElement>) {
    e.preventDefault()
    setError('')
    setLoading(true)
    try {
      if (mode === 'login') {
        await onLogin({email: usuario.trim(), password: clave})
      } else {
        await onRegister({
          email: usuario.trim(),
          firstName: firstName.trim(),
          lastName: lastName.trim(),
          password: clave
        })
      }
    } catch (err) {
      setError(err instanceof Error ? err.message : 'No se pudo completar la operación.')
    } finally {
      setLoading(false)
    }
  }

  function switchMode() {
    setMode(m => (m === 'login' ? 'register' : 'login'))
    setError('')
  }

  const canSubmit = mode === 'login'
    ? Boolean(usuario.trim() && clave)
    : Boolean(usuario.trim() && firstName.trim() && lastName.trim() && clave.length >= 8)

  return (
    <>
      <Header/>
      <main>
        <section className="login-card">
          <h1>{mode === 'login' ? 'Iniciar sesión' : 'Crear cuenta'}</h1>
          <p>
            {mode === 'login'
              ? 'Ingresa tus credenciales para consultar contribuyentes y comprobantes.'
              : 'Registra una cuenta nueva para acceder a la consulta fiscal.'}
          </p>
          <form onSubmit={onSubmit}>
            {mode === 'register' && (
              <>
                <label>
                  Nombre
                  <input
                    type="text"
                    autoComplete="given-name"
                    required
                    value={firstName}
                    onChange={e => setFirstName(e.target.value)}
                  />
                </label>
                <label>
                  Apellido
                  <input
                    type="text"
                    autoComplete="family-name"
                    required
                    value={lastName}
                    onChange={e => setLastName(e.target.value)}
                  />
                </label>
              </>
            )}
            <label>
              {mode === 'login' ? 'Usuario o correo' : 'Correo electrónico'}
              <input
                type={mode === 'login' ? 'text' : 'email'}
                autoComplete="username"
                required
                value={usuario}
                onChange={e => setUsuario(e.target.value)}
              />
            </label>
            <label>
              Contraseña
              <input
                type="password"
                autoComplete={mode === 'login' ? 'current-password' : 'new-password'}
                minLength={mode === 'register' ? 8 : undefined}
                required
                value={clave}
                onChange={e => setClave(e.target.value)}
              />
            </label>
            {error && <p role="alert">{error}</p>}
            <button type="submit" disabled={loading || !canSubmit}>
              {loading
                ? (mode === 'login' ? 'Ingresando…' : 'Creando cuenta…')
                : (mode === 'login' ? 'Ingresar' : 'Crear cuenta')}
            </button>
          </form>
          <button type="button" className="login-switch" onClick={switchMode}>
            {mode === 'login' ? '¿No tienes cuenta? Crear cuenta' : '¿Ya tienes cuenta? Iniciar sesión'}
          </button>
        </section>
      </main>
    </>
  )
}
