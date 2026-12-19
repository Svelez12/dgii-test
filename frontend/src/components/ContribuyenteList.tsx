import type {Contribuyente} from '../types/fiscal'
import {formatName} from '../utils/format'
import Pagination from './Pagination'
import StatusMessage from './StatusMessage'

export interface ContribuyenteListProps {
  query: string
  list: Contribuyente[]
  total: number | null
  selectedId: string
  page: number
  size: number
  invalid: boolean
  loading: boolean
  error: Error | null
  listKey: string
  onSearchChange: (value: string) => void
  onSelect: (rncCedula: string) => void
  onPageChange: (page: number) => void
  onSizeChange: (size: number) => void
  onRetry: () => void
}

export default function ContribuyenteList({
  query,
  list,
  total,
  selectedId,
  page,
  size,
  invalid,
  loading,
  error,
  listKey,
  onSearchChange,
  onSelect,
  onPageChange,
  onSizeChange,
  onRetry
}: ContribuyenteListProps) {
  return (
    <aside>
      <h3>Contribuyentes {total !== null && !invalid && <em>{total}</em>}</h3>
      <input
        type="search"
        maxLength={200}
        aria-label="Buscar por nombre, RNC o cédula"
        placeholder="Buscar por nombre, RNC o cédula"
        value={query}
        onChange={e => onSearchChange(e.target.value)}
      />
      {!invalid && (loading || error ? (
        <StatusMessage error={error} onRetry={onRetry}/>
      ) : (
        !list.length && <p>Sin coincidencias</p>
      ))}
      <div className="list" key={listKey}>
        {list.map(p => (
          <button
            key={p.rncCedula}
            aria-pressed={selectedId === p.rncCedula}
            onClick={() => onSelect(p.rncCedula)}
          >
            {formatName(p)}
            <span>{p.tipoDocumento} · {p.rncCedula}</span>
          </button>
        ))}
      </div>
      {total !== null && !invalid && (
        <Pagination
          label="contribuyentes"
          total={total}
          page={page}
          size={size}
          onPage={onPageChange}
          onSize={onSizeChange}
        />
      )}
    </aside>
  )
}
