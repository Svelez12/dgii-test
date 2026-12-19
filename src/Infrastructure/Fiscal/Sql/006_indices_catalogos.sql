CREATE INDEX IF NOT EXISTS ix_contribuyente_catalogos
    ON fiscal.contribuyente (estatus, tipo, documento, nombre, rnc_cedula);
