CREATE SCHEMA fiscal;

CREATE TABLE fiscal.estatus (
    codigo text PRIMARY KEY,
    nombre text NOT NULL UNIQUE
);
CREATE TABLE fiscal.tipo_contribuyente (
    codigo text PRIMARY KEY,
    nombre text NOT NULL UNIQUE
);
CREATE TABLE fiscal.tipo_documento (
    codigo text PRIMARY KEY,
    nombre text NOT NULL UNIQUE,
    longitud smallint NOT NULL CHECK (longitud BETWEEN 1 AND 20),
    UNIQUE (codigo, longitud)
);
INSERT INTO fiscal.estatus VALUES ('A','activo'), ('I','inactivo');
INSERT INTO fiscal.tipo_contribuyente VALUES ('F','PERSONA FISICA'), ('J','PERSONA JURIDICA');
INSERT INTO fiscal.tipo_documento VALUES ('RNC','RNC',9), ('CED','Cédula',11);

CREATE TABLE fiscal.contribuyente (
    rnc_cedula text PRIMARY KEY CHECK (rnc_cedula ~ '^[0-9]+$'),
    nombre text NOT NULL CHECK (btrim(nombre) <> ''),
    tipo text NOT NULL REFERENCES fiscal.tipo_contribuyente,
    estatus text NOT NULL REFERENCES fiscal.estatus,
    documento text NOT NULL,
    longitud smallint GENERATED ALWAYS AS (length(rnc_cedula)) STORED,
    FOREIGN KEY (documento, longitud) REFERENCES fiscal.tipo_documento (codigo, longitud)
);

CREATE TABLE fiscal.parametro_impuesto (
    impuesto text NOT NULL CHECK (btrim(impuesto) <> ''),
    vigente_desde date NOT NULL,
    porcentaje numeric(7,4) NOT NULL CHECK (porcentaje BETWEEN 0 AND 100),
    PRIMARY KEY (impuesto, vigente_desde),
    UNIQUE (impuesto, vigente_desde, porcentaje)
);
INSERT INTO fiscal.parametro_impuesto VALUES ('ITBIS', DATE '2000-01-01', 18);

CREATE TABLE fiscal.comprobante (
    rnc_cedula text NOT NULL REFERENCES fiscal.contribuyente,
    ncf text NOT NULL CHECK (btrim(ncf) <> ''),
    fecha_emision date NOT NULL,
    monto numeric(16,2) NOT NULL CHECK (monto > 0 AND monto <> 'NaN'),
    impuesto text NOT NULL DEFAULT 'ITBIS' CHECK (impuesto = 'ITBIS'),
    vigente_desde date NOT NULL CHECK (vigente_desde <= fecha_emision),
    tasa_itbis numeric(7,4) NOT NULL,
    PRIMARY KEY (rnc_cedula, ncf),
    FOREIGN KEY (impuesto, vigente_desde, tasa_itbis)
        REFERENCES fiscal.parametro_impuesto (impuesto, vigente_desde, porcentaje)
);
CREATE INDEX ix_comprobante_impuesto ON fiscal.comprobante (impuesto, vigente_desde, tasa_itbis);

CREATE VIEW fiscal.v_contribuyente AS
SELECT c.rnc_cedula AS "rncCedula", c.nombre, t.nombre AS tipo, e.nombre AS estatus,
       d.nombre AS "tipoDocumento"
FROM fiscal.contribuyente c
JOIN fiscal.tipo_contribuyente t ON t.codigo = c.tipo
JOIN fiscal.estatus e ON e.codigo = c.estatus
JOIN fiscal.tipo_documento d ON d.codigo = c.documento;

CREATE VIEW fiscal.v_comprobante AS
SELECT rnc_cedula AS "rncCedula", ncf AS "NCF", monto,
       fecha_emision AS "fechaEmision", tasa_itbis AS "tasaItbis"
FROM fiscal.comprobante;

CREATE PROCEDURE fiscal.guardar_contribuyente(p_numero text, p_nombre text, p_tipo text, p_estatus text, p_documento text)
LANGUAGE sql AS $$
    INSERT INTO fiscal.contribuyente (rnc_cedula, nombre, tipo, estatus, documento)
    VALUES (p_numero, btrim(p_nombre), p_tipo, p_estatus, p_documento)
    ON CONFLICT (rnc_cedula) DO UPDATE SET nombre = excluded.nombre, tipo = excluded.tipo,
        estatus = excluded.estatus, documento = excluded.documento;
$$;

CREATE PROCEDURE fiscal.programar_impuesto(p_impuesto text, p_desde date, p_porcentaje numeric)
LANGUAGE plpgsql AS $$
BEGIN
    IF p_porcentaje <> round(p_porcentaje, 4) OR p_porcentaje NOT BETWEEN 0 AND 100 THEN
        RAISE EXCEPTION 'Porcentaje inválido' USING ERRCODE = '22003';
    END IF;
    INSERT INTO fiscal.parametro_impuesto VALUES (p_impuesto, p_desde, p_porcentaje);
END;
$$;

CREATE PROCEDURE fiscal.registrar_comprobante(p_numero text, p_ncf text, p_fecha date, p_monto numeric)
LANGUAGE plpgsql AS $$
BEGIN
    IF p_monto <> round(p_monto, 2) THEN
        RAISE EXCEPTION 'El monto admite dos decimales' USING ERRCODE = '22003';
    END IF;
    INSERT INTO fiscal.comprobante (rnc_cedula, ncf, fecha_emision, monto, vigente_desde, tasa_itbis)
    SELECT p_numero, upper(btrim(p_ncf)), p_fecha, p_monto, vigente_desde, porcentaje
    FROM fiscal.parametro_impuesto
    WHERE impuesto = 'ITBIS' AND vigente_desde <= p_fecha
    ORDER BY vigente_desde DESC LIMIT 1;
    IF NOT FOUND THEN
        RAISE EXCEPTION 'No existe una tasa vigente para la fecha de emisión' USING ERRCODE = '22023';
    END IF;
END;
$$;

CREATE PROCEDURE fiscal.listar_contribuyentes(IN p_numero text, OUT filas jsonb)
LANGUAGE sql AS $$
    SELECT coalesce(jsonb_agg(c ORDER BY c.nombre, c."rncCedula"), '[]')
    FROM fiscal.v_contribuyente c WHERE p_numero IS NULL OR c."rncCedula" = p_numero;
$$;

CREATE PROCEDURE fiscal.listar_comprobantes(IN p_numero text, OUT filas jsonb)
LANGUAGE sql AS $$
    SELECT coalesce(jsonb_agg(c ORDER BY c."rncCedula", c."NCF"), '[]')
    FROM fiscal.v_comprobante c WHERE p_numero IS NULL OR c."rncCedula" = p_numero;
$$;
