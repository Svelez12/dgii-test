CREATE INDEX ix_comprobante_documento_fecha ON fiscal.comprobante (rnc_cedula, fecha_emision DESC, ncf);
CREATE INDEX ix_contribuyente_nombre ON fiscal.contribuyente (nombre, rnc_cedula);

CREATE FUNCTION fiscal.normalizar(text) RETURNS text
LANGUAGE sql IMMUTABLE STRICT AS $$
    SELECT lower(translate($1, 'ÁÉÍÓÚÜÑáéíóúüñ-', 'AEIOUUNaeiouun'));
$$;

CREATE FUNCTION fiscal.pagina_contribuyentes(buscar text, desde date, hasta date, salto int, limite int)
RETURNS jsonb LANGUAGE sql STABLE AS $$
    WITH filtrados AS NOT MATERIALIZED (
        SELECT c.* FROM fiscal.v_contribuyente c
        WHERE (buscar = '' OR strpos(fiscal.normalizar(c.nombre || ' ' || c."rncCedula"), fiscal.normalizar(buscar)) > 0)
          AND ((desde IS NULL AND hasta IS NULL) OR EXISTS (
              SELECT 1 FROM fiscal.comprobante f WHERE f.rnc_cedula = c."rncCedula"
                AND (desde IS NULL OR f.fecha_emision >= desde)
                AND (hasta IS NULL OR f.fecha_emision <= hasta)
          ))
    ), pagina AS (
        SELECT * FROM filtrados ORDER BY nombre, "rncCedula" LIMIT limite OFFSET salto
    )
    SELECT jsonb_build_object('total', (SELECT count(*) FROM filtrados),
        'filas', coalesce(jsonb_agg(p ORDER BY nombre, "rncCedula"), '[]')) FROM pagina p;
$$;

CREATE FUNCTION fiscal.pagina_comprobantes(numero text, desde date, hasta date, salto int, limite int)
RETURNS jsonb LANGUAGE sql STABLE AS $$
    WITH filtrados AS NOT MATERIALIZED (
        SELECT * FROM fiscal.v_comprobante
        WHERE "rncCedula" = numero
          AND (desde IS NULL OR "fechaEmision" >= desde)
          AND (hasta IS NULL OR "fechaEmision" <= hasta)
    ), pagina AS (
        SELECT * FROM filtrados ORDER BY "fechaEmision" DESC, "NCF" LIMIT limite OFFSET salto
    )
    SELECT jsonb_build_object('total', count(*),
        'totalItbis', coalesce(sum(round(monto * "tasaItbis" / 100, 2)), 0),
        'filas', coalesce((SELECT jsonb_agg(p ORDER BY "fechaEmision" DESC, "NCF") FROM pagina p), '[]'))
    FROM filtrados;
$$;

CREATE PROCEDURE fiscal.paginar_contribuyentes(text, date, date, int, int, OUT resultado jsonb)
LANGUAGE sql AS $$ SELECT fiscal.pagina_contribuyentes($1,$2,$3,$4,$5); $$;

CREATE PROCEDURE fiscal.paginar_comprobantes(text, date, date, int, int, OUT resultado jsonb)
LANGUAGE sql AS $$ SELECT fiscal.pagina_comprobantes($1,$2,$3,$4,$5); $$;
