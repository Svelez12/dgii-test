export interface StatusMessageProps {
  error: Error | null
  onRetry: () => void
}

export default function StatusMessage({error, onRetry}: StatusMessageProps) {
  return (
    <p role="status">
      {error ? (
        <>No se pudo cargar la información. <button onClick={onRetry}>Reintentar</button></>
      ) : (
        'Cargando…'
      )}
    </p>
  )
}
