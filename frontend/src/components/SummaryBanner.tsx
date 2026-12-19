import {formatMoney} from '../utils/format'

export interface SummaryBannerProps {
  hasDateRange: boolean
  totalItbis: number
  totalComprobantes: number
}

export default function SummaryBanner({hasDateRange, totalItbis, totalComprobantes}: SummaryBannerProps) {
  return (
    <div className="summary">
      <div>
        {hasDateRange ? 'ITBIS del período' : 'Total de ITBIS'}
        <strong>{formatMoney(totalItbis)}</strong>
      </div>
      <div>
        Comprobantes
        <strong>{totalComprobantes}</strong>
      </div>
    </div>
  )
}
