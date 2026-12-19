import {useEffect, useMemo, useState} from 'react'
import ContribuyenteList from '../components/ContribuyenteList'
import DetailPanel from '../components/DetailPanel'
import FilterBar from '../components/FilterBar'
import Header from '../components/Header'
import useApi from '../hooks/useApi'
import useDebounce from '../hooks/useDebounce'
import {buildContribuyentesPath, getCatalogos, getContribuyentes} from '../services/fiscalService'
import type {CatalogFilter, DateRangeFilter} from '../types/fiscal'

export interface ConsultaPageProps {
  user: string
  onLogout: () => void
}

const EMPTY_DATES: DateRangeFilter = {desde: '', hasta: ''}
const EMPTY_CATALOGS: CatalogFilter = {estatus: '', tipo: '', documento: ''}

export default function ConsultaPage({user, onLogout}: ConsultaPageProps) {
  const [query, setQuery] = useState('')
  const debouncedTerm = useDebounce(query.trim(), 250)
  const [selected, setSelected] = useState('')
  const [page, setPage] = useState(1)
  const [size, setSize] = useState(5)
  const [dates, setDates] = useState<DateRangeFilter>(EMPTY_DATES)
  const [catalogs, setCatalogs] = useState<CatalogFilter>(EMPTY_CATALOGS)
  const [invoiceSize, setInvoiceSize] = useState(5)

  const {desde, hasta} = dates
  const {estatus, tipo, documento} = catalogs
  const invalid = Boolean(desde && hasta && desde > hasta)
  const hasFilters = Boolean(desde || hasta || estatus || tipo || documento)

  useEffect(() => {
    setPage(1)
  }, [debouncedTerm])

  const {data: catalogData} = useApi('catalogos', getCatalogos)

  const path = useMemo(
    () =>
      buildContribuyentesPath({
        pagina: page,
        tamano: size,
        buscar: debouncedTerm,
        dates,
        catalogs
      }),
    [page, size, debouncedTerm, dates, catalogs]
  )

  const {data: people, loading, error, retry} = useApi(
    invalid ? null : path,
    signal => getContribuyentes(path, signal)
  )

  const list = invalid ? [] : people?.filas ?? []
  const person = list.find(p => p.rncCedula === selected) ?? list[0]
  const rangeKey = `${desde}:${hasta}`

  function handleDatesChange(next: DateRangeFilter) {
    setDates(next)
    setPage(1)
  }

  function handleCatalogsChange(next: CatalogFilter) {
    setCatalogs(next)
    setPage(1)
  }

  function handleClearFilters() {
    setDates(EMPTY_DATES)
    setCatalogs(EMPTY_CATALOGS)
    setPage(1)
  }

  return (
    <>
      <Header user={user} onLogout={onLogout}/>
      <main>
        <h1>Consulta de contribuyentes</h1>
        <p>Selecciona un contribuyente para consultar sus comprobantes y el ITBIS reportado.</p>
        <FilterBar
          dates={dates}
          catalogs={catalogs}
          catalogData={catalogData}
          hasFilters={hasFilters}
          onDatesChange={handleDatesChange}
          onCatalogsChange={handleCatalogsChange}
          onClear={handleClearFilters}
        />
        {invalid && <p role="alert">La fecha inicial debe ser anterior o igual a la final.</p>}
        <article>
          <ContribuyenteList
            query={query}
            list={list}
            total={people?.total ?? null}
            selectedId={person?.rncCedula ?? ''}
            page={page}
            size={size}
            invalid={invalid}
            loading={loading}
            error={error}
            listKey={path}
            onSearchChange={setQuery}
            onSelect={setSelected}
            onPageChange={setPage}
            onSizeChange={n => {
              setSize(n)
              setPage(1)
            }}
            onRetry={retry}
          />
          <section aria-live="polite">
            {person ? (
              <DetailPanel
                key={`${person.rncCedula}:${rangeKey}`}
                person={person}
                dates={dates}
                size={invoiceSize}
                onSizeChange={setInvoiceSize}
              />
            ) : (
              <p>
                {invalid
                  ? 'Revisa las fechas seleccionadas.'
                  : people
                    ? 'No hay datos para estos filtros.'
                    : 'Consultando contribuyentes…'}
              </p>
            )}
          </section>
        </article>
      </main>
    </>
  )
}
