import type {
  CatalogosFiscales,
  Comprobante,
  ComprobantesQuery,
  Contribuyente,
  ContribuyentesQuery,
  PaginaFiscal
} from '../types/fiscal'
import {apiRequest} from './apiClient'

export function buildContribuyentesPath(query: ContribuyentesQuery): string {
  const params = new URLSearchParams()
  if (query.dates.desde) params.set('desde', query.dates.desde)
  if (query.dates.hasta) params.set('hasta', query.dates.hasta)
  params.set('pagina', String(query.pagina))
  params.set('tamano', String(query.tamano))
  if (query.buscar) params.set('buscar', query.buscar)
  if (query.catalogs.estatus) params.set('estatus', query.catalogs.estatus)
  if (query.catalogs.tipo) params.set('tipo', query.catalogs.tipo)
  if (query.catalogs.documento) params.set('documento', query.catalogs.documento)
  return 'consulta/contribuyentes?' + params.toString()
}

export function buildComprobantesPath(query: ComprobantesQuery): string {
  const params = new URLSearchParams()
  if (query.dates.desde) params.set('desde', query.dates.desde)
  if (query.dates.hasta) params.set('hasta', query.dates.hasta)
  params.set('pagina', String(query.pagina))
  params.set('tamano', String(query.tamano))
  return 'consulta/contribuyentes/' + encodeURIComponent(query.rncCedula) + '/comprobantes?' + params.toString()
}

export function getCatalogos(signal?: AbortSignal): Promise<CatalogosFiscales> {
  return apiRequest<CatalogosFiscales>('catalogos', {signal})
}

export function getContribuyentes(path: string, signal?: AbortSignal): Promise<PaginaFiscal<Contribuyente>> {
  return apiRequest<PaginaFiscal<Contribuyente>>(path, {signal})
}

export function getComprobantes(path: string, signal?: AbortSignal): Promise<PaginaFiscal<Comprobante>> {
  return apiRequest<PaginaFiscal<Comprobante>>(path, {signal})
}
