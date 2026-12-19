# Referencia de la API

[Volver al inicio](../README.md)

Las rutas no tienen prefijo `/api`. En desarrollo, `/swagger` permite explorar los endpoints. Los cuerpos usan JSON. Para las rutas protegidas, envía `Authorization: Bearer <accessToken>`.

## Endpoints

| Método | Ruta | Acceso | Resultado satisfactorio |
| --- | --- | --- | --- |
| POST | `/users/register` | Público | 200, GUID del usuario |
| POST | `/users/login` | Público | 200, `accessToken` y `refreshToken` |
| POST | `/users/refresh-token` | Público, requiere refresh token válido | 200, nuevo par de tokens |
| GET | `/users/{userId}` | JWT y permiso `users:access` | 200, datos del usuario |
| POST | `/todos` | JWT, mismo propietario | 200, GUID de la tarea |
| GET | `/todos?userId={guid}` | JWT, mismo propietario | 200, lista de tareas |
| GET | `/todos/{id:guid}` | JWT, propietario | 200, tarea |
| PUT | `/todos/{id:guid}` | JWT, propietario | 204 |
| PUT | `/todos/{id:guid}/complete` | JWT, propietario | 204 |
| DELETE | `/todos/{id:guid}` | JWT, propietario | 204 |
| GET | `/health` | Público | Estado de salud, incluida la base de datos |
| GET | `/alive` | Público, solo Development | Estado de vida del proceso |

El proveedor de permisos está pendiente de implementación: `/users/{userId}` devuelve 403 para un usuario autenticado sin `users:access`.

## Contratos y validaciones

Registro:

```json
{
  "email": "demo@example.com",
  "firstName": "Ana",
  "lastName": "Pérez",
  "password": "EjemploLocal123!"
}
```

Nombre y apellido son obligatorios; el correo debe ser válido y único; la contraseña requiere al menos ocho caracteres. Login recibe `email` y `password`. Renovación recibe únicamente `refreshToken`.

Creación de tarea:

```json
{
  "userId": "00000000-0000-0000-0000-000000000001",
  "description": "Revisar la documentación",
  "dueDate": null,
  "labels": ["documentacion"],
  "priority": 0
}
```

Sustituye `userId` por el identificador real del usuario autenticado. La descripción de creación es obligatoria y admite hasta 255 caracteres. `dueDate` es opcional; cuando se proporciona, el validador exige una fecha igual o posterior a `DateTime.Today`. Utiliza fechas ISO 8601 en UTC para intercambiar fechas con la API.

| Prioridad | Valor |
| --- | --- |
| Normal | 0 |
| Low | 1 |
| Medium | 2 |
| High | 3 |
| Top | 4 |

Actualizar solo admite `{"description":"Nueva descripción"}` y su validador permite hasta 500 caracteres. Completar y eliminar no necesitan cuerpo. Una tarea ya completada produce un error al intentar completarla otra vez.

La consulta de tareas devuelve `id`, `userId`, `description`, `dueDate`, `labels`, `isCompleted`, `createdAt` y `completedAt`. Los DTO actuales no exponen la prioridad. El listado no tiene paginación ni orden explícito.

## Ejemplo completo en PowerShell

Define `$baseUrl` con el endpoint real de `web-api` publicado en el dashboard. La dirección del ejemplo corresponde al perfil HTTP de ejecución directa. Usa un correo nuevo para repetir el registro.

```powershell
$baseUrl = 'http://localhost:5000'
$registration = @{
    email = 'demo@example.com'
    firstName = 'Ana'
    lastName = 'Pérez'
    password = 'EjemploLocal123!'
}
$userId = Invoke-RestMethod -Method Post -Uri "$baseUrl/users/register" `
    -ContentType 'application/json' -Body ($registration | ConvertTo-Json)

$credentials = @{ email = $registration.email; password = $registration.password }
$tokens = Invoke-RestMethod -Method Post -Uri "$baseUrl/users/login" `
    -ContentType 'application/json' -Body ($credentials | ConvertTo-Json)
$headers = @{ Authorization = "Bearer $($tokens.accessToken)" }

$todo = @{
    userId = $userId
    description = 'Revisar la documentación'
    dueDate = $null
    labels = @('documentacion')
    priority = 0
}
$todoId = Invoke-RestMethod -Method Post -Uri "$baseUrl/todos" -Headers $headers `
    -ContentType 'application/json' -Body ($todo | ConvertTo-Json)

Invoke-RestMethod -Uri "$baseUrl/todos?userId=$userId" -Headers $headers
Invoke-RestMethod -Method Put -Uri "$baseUrl/todos/$todoId/complete" -Headers $headers

$refresh = @{ refreshToken = $tokens.refreshToken }
$tokens = Invoke-RestMethod -Method Post -Uri "$baseUrl/users/refresh-token" `
    -ContentType 'application/json' -Body ($refresh | ConvertTo-Json)
$headers = @{ Authorization = "Bearer $($tokens.accessToken)" }
```

Conserva el nuevo refresh token tras cada renovación: el valor anterior se reemplaza en la base de datos.

## Errores y límites

`CustomResults.Problem` traduce errores de validación y de tipo Problem a 400, recursos no encontrados a 404 y conflictos a 409. Los demás tipos producen 500. La validación puede agregar una colección `errors` a `ProblemDetails`. Las excepciones no controladas pasan por el manejador global.

La autenticación del middleware puede responder 401 y la autorización 403. Hay una particularidad del código actual: `UserErrors.Unauthorized()` se define como `Error.Failure`, por lo que su conversión mediante `CustomResults` produce 500; no debe confundirse con el 401/403 del middleware.

El límite global por defecto es de 100 solicitudes por 60 segundos. Registro, login y renovación comparten además la política de autenticación de 10 solicitudes por 60 segundos. La partición utiliza `User.Identity.Name`, o la IP cuando no existe ese nombre, o `anonymous` como último recurso. El rechazo produce 429; no se garantiza el mismo cuerpo ProblemDetails para los rechazos del middleware.
