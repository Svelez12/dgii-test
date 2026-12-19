import {useCallback, useEffect, useState} from 'react'

export interface UseApiResult<T> {
  data: T | null
  loading: boolean
  error: Error | null
  retry: () => void
}

export default function useApi<T>(
  key: string | null,
  fetcher: (signal: AbortSignal) => Promise<T>
): UseApiResult<T> {
  const [state, setState] = useState<{
    key: string | null
    data: T | null
    error: Error | null
  }>({key: null, data: null, error: null})
  const [attempt, setAttempt] = useState(0)

  const retry = useCallback(() => {
    setAttempt(prev => prev + 1)
  }, [])

  useEffect(() => {
    if (!key) return
    const controller = new AbortController()
    setState({key: null, data: null, error: null})

    fetcher(controller.signal)
      .then(data => {
        if (!controller.signal.aborted) {
          setState({key, data, error: null})
        }
      })
      .catch((error: unknown) => {
        if (controller.signal.aborted) return
        console.error('Error de consulta fiscal', error)
        setState({
          key,
          data: null,
          error: error instanceof Error ? error : new Error('Error de red')
        })
      })

    return () => controller.abort()
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [key, attempt])

  const matches = key !== null && state.key === key
  return {
    data: matches ? state.data : null,
    loading: key !== null && !matches,
    error: matches ? state.error : null,
    retry
  }
}
