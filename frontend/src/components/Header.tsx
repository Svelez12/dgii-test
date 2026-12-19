export interface HeaderProps {
  user?: string
  onLogout?: () => void
}

export default function Header({user, onLogout}: HeaderProps) {
  return (
    <header>
      <nav>
        <b><i/>DGII</b> Dirección General de Impuestos Internos
        {user && onLogout && (
          <button className="nav-logout" onClick={onLogout}>
            Cerrar sesión ({user})
          </button>
        )}
      </nav>
    </header>
  )
}
