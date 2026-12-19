import type {Contribuyente} from '../types/fiscal'

export function formatMoney(value: number): string {
  return 'RD$ ' + value.toLocaleString('en-US', {
    minimumFractionDigits: 2,
    maximumFractionDigits: 2
  })
}

export function formatName(person: Pick<Contribuyente, 'nombre'>): string {
  return person.nombre.toLowerCase().replace(/(^| )\p{L}/gu, c => c.toUpperCase())
}

export function formatType(person: Pick<Contribuyente, 'tipo'>): string {
  return person.tipo === 'PERSONA FISICA' ? 'Persona física' : 'Persona jurídica'
}

export function formatDate(isoDate: string): string {
  return isoDate.split('-').reverse().join('/')
}

export function getInitials(nombre: string): string {
  return nombre.split(' ').slice(0, 2).map(word => word[0] ?? '').join('')
}
