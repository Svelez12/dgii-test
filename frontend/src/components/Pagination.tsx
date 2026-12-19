export interface PaginationProps {
  label: string
  total: number
  page: number
  size: number
  onPage: (page: number) => void
  onSize: (size: number) => void
}

const PAGE_SIZES = [1, 5, 10, 25, 50, 100]

export default function Pagination({label, total, page, size, onPage, onSize}: PaginationProps) {
  const last = Math.max(1, Math.ceil(total / size))
  const first = (page - 1) * size + 1

  return (
    <div className="pager" role="group" aria-label={'Paginación de ' + label}>
      <label>
        Filas{' '}
        <select
          aria-label={'Filas por página de ' + label}
          value={size}
          onChange={e => onSize(Number(e.target.value))}
        >
          {PAGE_SIZES.map(n => <option key={n}>{n}</option>)}
        </select>
      </label>
      <output>{total ? `${first}–${Math.min(page * size, total)}` : 0} de {total}</output>
      <div>
        <button
          disabled={page <= 1}
          aria-label={'Página anterior de ' + label}
          onClick={() => onPage(page - 1)}
        >
          ‹
        </button>
        <button
          disabled={page >= last}
          aria-label={'Página siguiente de ' + label}
          onClick={() => onPage(page + 1)}
        >
          ›
        </button>
      </div>
    </div>
  )
}
