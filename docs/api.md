# Referencia de la API

[Volver al inicio](../README.md)

Todas las rutas de negocio usan el prefijo `/api`. En desarrollo, `/swagger` permite explorar los endpoints. Los cuerpos usan JSON. Para las rutas protegidas, envía `Authorization: Bearer <token>` o la cookie `HttpOnly` `dgii_token`.

## Endpoints

| Método | Ruta | Acceso | Resultado satisfactorio |
| --- | --- | --- | --- |
| POST | `/api/auth/register` | Público (rate limit auth) | 201, usuario registrado |
| POST | `/api/auth/login` | Público (rate limit auth) | 200, tokens JWT y cookies `HttpOnly` |
| POST | `/api/auth/refresh` | Público (rate limit auth) | 200, nuevo par de tokens (rotación) |
| POST | `/api/auth/logout` | Público | 204, revoca sesión y limpia cookies |
| GET | `/api/auth/me` | JWT o cookie `dgii_token` | 200, datos del usuario autenticado |
| GET | `/api/catalogos` | JWT o cookie `dgii_token` | 200, catálogos fiscales y tasas ITBIS |
| GET | `/api/contribuyentes` | JWT o cookie `dgii_token` | 200, lista completa de contribuyentes |
| GET | `/api/contribuyentes/{id}/comprobantes` | JWT o cookie `dgii_token` | 200, comprobantes y total ITBIS del contribuyente |
| GET | `/api/comprobantes` | JWT o cookie `dgii_token` | 200, lista completa de comprobantes |
| GET | `/api/consulta/contribuyentes` | JWT o cookie `dgii_token` | 200, listado paginado y filtrado |
| GET | `/api/consulta/contribuyentes/{id}/comprobantes` | JWT o cookie `dgii_token` | 200, comprobantes paginados, filtrados y total ITBIS |
| GET | `/health` | Público | Estado de salud, incluida la base de datos |
| GET | `/alive` | Público, solo Development | Estado de vida del proceso |

## Contratos y validaciones

### Registro (`POST /api/auth/register`)

```json
{
  "email": "demo@example.com",
  "firstName": "Ana",
  "lastName": "Pérez",
  "password": "EjemploLocal123!"
}
```

Nombre y apellido son obligatorios; el correo debe ser válido y único; la contraseña requiere al menos ocho caracteres.

### Login (`POST /api/auth/login`)

Recibe `email` y `password`. Devuelve `token` y `refreshToken`, además de establecer las cookies `HttpOnly` (`dgii_token` y `dgii_refresh`).

### Renovación (`POST /api/auth/refresh`)

Recibe `refreshToken` (o toma la cookie `dgii_refresh`). Rota el refresh token: el valor anterior deja de ser válido y responde `401` si se reutiliza.

### Filtros de consulta paginada

`/api/consulta/contribuyentes` y `/api/consulta/contribuyentes/{id}/comprobantes` admiten:

- `pagina` (entero >= 1) y `tamano` (1 a 100)
- `buscar` (coincidencia en RNC/cédula o razón social, en el listado de contribuyentes)
- `desde` y `hasta` (rango de fechas `YYYY-MM-DD`; si `desde > hasta` responde `400`)
- `estatus` (`A` / `I`), `tipo` (`F` / `J`) y `documento` (`RNC` / `CED`) en el listado de contribuyentes

## Errores y límites

`CustomResults.Problem` traduce errores de validación y de tipo Problem a `400`, recursos no encontrados a `404` y conflictos a `409`. Los demás tipos producen `500`. Las excepciones no controladas pasan por el manejador global.

La autenticación del middleware responde `401` y la autorización `403`.

El límite global por defecto es de 100 solicitudes por 60 segundos. Registro, login y renovación comparten la política de autenticación de 10 solicitudes por 60 segundos (`429` al exceder el límite).
