CREATE OR REPLACE FUNCTION fiscal.pagina_contribuyentes(
    buscar text,
    desde date,
    hasta date,
    salto int,
    limite int,
    p_estatus text,
    p_tipo text,
    p_documento text
)
RETURNS jsonb LANGUAGE sql STABLE AS $$
    WITH filtrados AS NOT MATERIALIZED (
        SELECT c.* FROM fiscal.v_contribuyente c
        JOIN fiscal.contribuyente base ON base.rnc_cedula = c."rncCedula"
        WHERE (buscar = '' OR strpos(fiscal.normalizar(c.nombre || ' ' || c."rncCedula"), fiscal.normalizar(buscar)) > 0)
          AND (p_estatus IS NULL OR p_estatus = '' OR base.estatus = p_estatus)
          AND (p_tipo IS NULL OR p_tipo = '' OR base.tipo = p_tipo)
          AND (p_documento IS NULL OR p_documento = '' OR base.documento = p_documento)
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

CREATE OR REPLACE PROCEDURE fiscal.paginar_contribuyentes(
    text, date, date, int, int, text, text, text, OUT resultado jsonb
)
LANGUAGE sql AS $$ SELECT fiscal.pagina_contribuyentes($1,$2,$3,$4,$5,$6,$7,$8); $$;
