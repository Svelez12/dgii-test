import {fireEvent, render, screen} from '@testing-library/react'
import Pagination from './Pagination'

describe('Pagination', () => {
  it('renders range and disables buttons on boundaries', () => {
    render(
      <Pagination
        label="contribuyentes"
        total={8}
        page={1}
        size={5}
        onPage={vi.fn()}
        onSize={vi.fn()}
      />
    )

    expect(screen.getByText('1–5 de 8')).toBeInTheDocument()
    expect(screen.getByRole('button', {name: 'Página anterior de contribuyentes'})).toBeDisabled()
    expect(screen.getByRole('button', {name: 'Página siguiente de contribuyentes'})).toBeEnabled()
  })

  it('renders zero state when total is 0', () => {
    render(
      <Pagination
        label="comprobantes"
        total={0}
        page={1}
        size={10}
        onPage={vi.fn()}
        onSize={vi.fn()}
      />
    )

    expect(screen.getByText('0 de 0')).toBeInTheDocument()
    expect(screen.getByRole('button', {name: 'Página anterior de comprobantes'})).toBeDisabled()
    expect(screen.getByRole('button', {name: 'Página siguiente de comprobantes'})).toBeDisabled()
  })

  it('calls onPage and onSize callbacks', () => {
    const onPage = vi.fn()
    const onSize = vi.fn()

    render(
      <Pagination
        label="contribuyentes"
        total={20}
        page={2}
        size={5}
        onPage={onPage}
        onSize={onSize}
      />
    )

    fireEvent.click(screen.getByRole('button', {name: 'Página anterior de contribuyentes'}))
    expect(onPage).toHaveBeenCalledWith(1)

    fireEvent.click(screen.getByRole('button', {name: 'Página siguiente de contribuyentes'}))
    expect(onPage).toHaveBeenCalledWith(3)

    fireEvent.change(screen.getByLabelText('Filas por página de contribuyentes'), {
      target: {value: '10'}
    })
    expect(onSize).toHaveBeenCalledWith(10)
  })
})
