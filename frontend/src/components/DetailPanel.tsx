import {useState} from 'react'
import useApi from '../hooks/useApi'
import {buildComprobantesPath, getComprobantes} from '../services/fiscalService'
import type {Contribuyente, DateRangeFilter} from '../types/fiscal'
import {formatName, formatType, getInitials} from '../utils/format'
import ComprobanteTable from './ComprobanteTable'
import Pagination from './Pagination'
import StatusMessage from './StatusMessage'
import SummaryBanner from './SummaryBanner'

export interface DetailPanelProps {
  person: Contribuyente
  dates: DateRangeFilter
  size: number
  onSizeChange: (size: number) => void
}

export default function DetailPanel({person, dates, size, onSizeChange}: DetailPanelProps) {
  const [page, setPage] = useState(1)
  const path = buildComprobantesPath({
    rncCedula: person.rncCedula,
    pagina: page,
    tamano: size,
    dates
  })
  const {data, error, retry} = useApi(path, signal => getComprobantes(path, signal))
  const hasDateRange = Boolean(dates.desde || dates.hasta)

  return (
    <>
      <div className="identity">
        <div className="avatar">{getInitials(person.nombre)}</div>
        <div>
          <h2>
            {formatName(person)} <small className={person.estatus}>{person.estatus}</small>
          </h2>
          <span>{formatType(person)} · {person.tipoDocumento} {person.rncCedula}</span>
        </div>
      </div>

      {!data ? (
        <StatusMessage error={error} onRetry={retry}/>
      ) : (
        <>
          <SummaryBanner
            hasDateRange={hasDateRange}
            totalItbis={data.totalItbis ?? 0}
            totalComprobantes={data.total}
          />
          <h3>Comprobantes fiscales</h3>
          <ComprobanteTable rows={data.filas}/>
          {!data.total && <p>Sin comprobantes reportados.</p>}
          <Pagination
            label="comprobantes"
            total={data.total}
            page={page}
            size={size}
            onPage={setPage}
            onSize={n => {
              onSizeChange(n)
              setPage(1)
            }}
          />
        </>
      )}
    </>
  )
}
