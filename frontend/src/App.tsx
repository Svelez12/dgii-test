import useAuth from './hooks/useAuth'
import ConsultaPage from './pages/ConsultaPage'
import LoginPage from './pages/LoginPage'

export default function App() {
  const {auth, login, register, logout} = useAuth()

  if (!auth.checked) return null
  if (!auth.user) {
    return (
      <LoginPage
        key={auth.reason}
        reason={auth.reason}
        onLogin={login}
        onRegister={register}
      />
    )
  }

  return <ConsultaPage user={auth.user} onLogout={logout}/>
}
