import type {Comprobante} from '../types/fiscal'
import {formatDate, formatMoney} from '../utils/format'

export interface ComprobanteTableProps {
  rows: Comprobante[]
}

export default function ComprobanteTable({rows}: ComprobanteTableProps) {
  return (
    <div className="scroll">
      <table>
        <thead>
          <tr>
            <th>NCF</th>
            <th>Emisión</th>
            <th>Monto</th>
            <th>Tasa</th>
            <th>ITBIS</th>
          </tr>
        </thead>
        <tbody>
          {rows.map(c => (
            <tr key={c.NCF}>
              <td>{c.NCF}</td>
              <td>{formatDate(c.fechaEmision)}</td>
              <td>{formatMoney(c.monto)}</td>
              <td>{c.tasaItbis} %</td>
              <td>{formatMoney(c.itbis)}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  )
}
