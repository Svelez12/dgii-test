import {formatDate, formatMoney, formatName, formatType, getInitials} from './format'

describe('format utils', () => {
  it('formats RD$ currency with two decimals', () => {
    expect(formatMoney(1234.5)).toBe('RD$ 1,234.50')
    expect(formatMoney(0)).toBe('RD$ 0.00')
  })

  it('formats names in title case supporting accented characters', () => {
    expect(formatName({nombre: 'MARÍA JOSÉ PÉREZ'})).toBe('María José Pérez')
  })

  it('formats taxpayer type labels', () => {
    expect(formatType({tipo: 'PERSONA FISICA'})).toBe('Persona física')
    expect(formatType({tipo: 'PERSONA JURIDICA'})).toBe('Persona jurídica')
  })

  it('converts ISO dates to dd/mm/yyyy', () => {
    expect(formatDate('2026-01-15')).toBe('15/01/2026')
  })

  it('returns up to two initials from a name', () => {
    expect(getInitials('Juan Perez Garcia')).toBe('JP')
    expect(getInitials('Solo')).toBe('S')
  })
})
