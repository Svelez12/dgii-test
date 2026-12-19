import {ApiError, apiRequest, setUnauthorizedHandler} from './apiClient'

describe('apiRequest', () => {
  afterEach(() => {
    vi.restoreAllMocks()
    setUnauthorizedHandler(null)
  })

  it('returns parsed JSON for successful responses', async () => {
    vi.stubGlobal('fetch', vi.fn().mockResolvedValue(new Response(JSON.stringify({ok: true}), {status: 200})))

    const result = await apiRequest<{ok: boolean}>('catalogos')
    expect(result).toEqual({ok: true})
  })

  it('returns undefined for 204 No Content responses', async () => {
    vi.stubGlobal('fetch', vi.fn().mockResolvedValue(new Response(null, {status: 204})))

    const result = await apiRequest<void>('auth/logout', {method: 'POST'})
    expect(result).toBeUndefined()
  })

  it('throws friendly ApiError for 429 Too Many Requests', async () => {
    vi.stubGlobal('fetch', vi.fn().mockResolvedValue(new Response(null, {status: 429})))

    await expect(apiRequest('auth/login', {method: 'POST'})).rejects.toMatchObject({
      name: 'ApiError',
      status: 429
    })
  })

  it('retries request once after successful token refresh on 401', async () => {
    const fetchMock = vi.fn()
      .mockResolvedValueOnce(new Response(null, {status: 401}))
      .mockResolvedValueOnce(new Response(null, {status: 200}))
      .mockResolvedValueOnce(new Response(JSON.stringify({total: 8}), {status: 200}))
    vi.stubGlobal('fetch', fetchMock)

    const result = await apiRequest<{total: number}>('contribuyentes')
    expect(result).toEqual({total: 8})
    expect(fetchMock).toHaveBeenCalledTimes(3)
    expect(fetchMock).toHaveBeenNthCalledWith(2, '/api/auth/refresh', expect.objectContaining({method: 'POST'}))
  })

  it('calls unauthorized handler when refresh fails on 401', async () => {
    const onUnauthorized = vi.fn()
    setUnauthorizedHandler(onUnauthorized)
    const fetchMock = vi.fn()
      .mockResolvedValueOnce(new Response(null, {status: 401}))
      .mockResolvedValueOnce(new Response(null, {status: 401}))
    vi.stubGlobal('fetch', fetchMock)

    await expect(apiRequest('contribuyentes')).rejects.toBeInstanceOf(ApiError)
    expect(onUnauthorized).toHaveBeenCalledTimes(1)
  })
})
