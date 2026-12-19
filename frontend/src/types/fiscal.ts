export interface Estatus {
  codigo: string
  nombre: string
}

export interface TipoContribuyente {
  codigo: string
  nombre: string
}

export interface TipoDocumento {
  codigo: string
  nombre: string
  longitud: number
}

export interface ParametroImpuesto {
  impuesto: string
  vigenteDesde: string
  porcentaje: number
}

export interface CatalogosFiscales {
  estatus: Estatus[]
  tiposContribuyente: TipoContribuyente[]
  tiposDocumento: TipoDocumento[]
  impuestos: ParametroImpuesto[]
}

export interface Contribuyente {
  rncCedula: string
  nombre: string
  tipo: string
  estatus: string
  tipoDocumento: string
}

export interface Comprobante {
  rncCedula: string
  NCF: string
  monto: number
  fechaEmision: string
  tasaItbis: number
  itbis: number
  itbis18?: number
}

export interface PaginaFiscal<T> {
  total: number
  filas: T[]
  totalItbis?: number
}

export interface DateRangeFilter {
  desde: string
  hasta: string
}

export interface CatalogFilter {
  estatus: string
  tipo: string
  documento: string
}

export interface ContribuyentesQuery {
  pagina: number
  tamano: number
  buscar: string
  dates: DateRangeFilter
  catalogs: CatalogFilter
}

export interface ComprobantesQuery {
  rncCedula: string
  pagina: number
  tamano: number
  dates: DateRangeFilter
}
