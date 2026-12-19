import type {CatalogFilter, CatalogosFiscales, DateRangeFilter} from '../types/fiscal'

export interface FilterBarProps {
  dates: DateRangeFilter
  catalogs: CatalogFilter
  catalogData: CatalogosFiscales | null
  hasFilters: boolean
  onDatesChange: (next: DateRangeFilter) => void
  onCatalogsChange: (next: CatalogFilter) => void
  onClear: () => void
}

export default function FilterBar({
  dates,
  catalogs,
  catalogData,
  hasFilters,
  onDatesChange,
  onCatalogsChange,
  onClear
}: FilterBarProps) {
  const {desde, hasta} = dates
  const {estatus, tipo, documento} = catalogs

  return (
    <div className="dates" role="group" aria-label="Filtros de consulta">
      <div>
        <b>Filtros</b>
        <span>{desde || hasta ? 'Solo contribuyentes con comprobantes en el período' : 'Todos los contribuyentes'}</span>
      </div>
      <label>
        Desde
        <input
          type="date"
          value={desde}
          max={hasta || '9999-12-31'}
          onChange={e => onDatesChange({...dates, desde: e.target.value})}
        />
      </label>
      <label>
        Hasta
        <input
          type="date"
          value={hasta}
          min={desde}
          max="9999-12-31"
          onChange={e => onDatesChange({...dates, hasta: e.target.value})}
        />
      </label>
      <label>
        Estatus
        <select
          value={estatus}
          onChange={e => onCatalogsChange({...catalogs, estatus: e.target.value})}
        >
          <option value="">Todos</option>
          {(catalogData?.estatus ?? []).map(x => (
            <option key={x.codigo} value={x.codigo}>{x.nombre}</option>
          ))}
        </select>
      </label>
      <label>
        Tipo
        <select
          value={tipo}
          onChange={e => onCatalogsChange({...catalogs, tipo: e.target.value})}
        >
          <option value="">Todos</option>
          {(catalogData?.tiposContribuyente ?? []).map(x => (
            <option key={x.codigo} value={x.codigo}>{x.nombre}</option>
          ))}
        </select>
      </label>
      <label>
        Documento
        <select
          value={documento}
          onChange={e => onCatalogsChange({...catalogs, documento: e.target.value})}
        >
          <option value="">Todos</option>
          {(catalogData?.tiposDocumento ?? []).map(x => (
            <option key={x.codigo} value={x.codigo}>{x.nombre}</option>
          ))}
        </select>
      </label>
      <button disabled={!hasFilters} onClick={onClear}>Limpiar</button>
    </div>
  )
}
