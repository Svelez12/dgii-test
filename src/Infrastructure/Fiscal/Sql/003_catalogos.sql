CREATE PROCEDURE fiscal.listar_catalogos(OUT catalogos jsonb)
LANGUAGE sql AS $$
    SELECT jsonb_build_object(
        'estatus', (SELECT coalesce(jsonb_agg(e ORDER BY codigo), '[]') FROM fiscal.estatus e),
        'tiposContribuyente', (SELECT coalesce(jsonb_agg(t ORDER BY codigo), '[]') FROM fiscal.tipo_contribuyente t),
        'tiposDocumento', (SELECT coalesce(jsonb_agg(d ORDER BY codigo), '[]') FROM fiscal.tipo_documento d),
        'impuestos', (SELECT coalesce(jsonb_agg(jsonb_build_object(
            'impuesto', impuesto, 'vigenteDesde', vigente_desde, 'porcentaje', porcentaje
        ) ORDER BY impuesto, vigente_desde), '[]') FROM fiscal.parametro_impuesto)
    );
$$;
