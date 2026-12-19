# Idiomas y traducciones

[Volver al inicio](../README.md)

La API admite español (`es`) e inglés (`en`). El idioma predeterminado de las solicitudes es español. Se utiliza el middleware de localización de ASP.NET Core y recursos `.resx`, sin servicios externos de traducción.

## Seleccionar un idioma

Envía `Accept-Language` en cada solicitud:

```http
POST /users/refresh-token HTTP/1.1
Accept-Language: es
Content-Type: application/json

{"refreshToken":"token-invalido"}
```

La respuesta conserva el código `Users.InvalidRefreshToken` y devuelve el mensaje «El token de renovación proporcionado no es válido o ha expirado». Con `Accept-Language: en`, devuelve «The provided refresh token is invalid or has expired».

`Content-Language` informa el idioma seleccionado. Se respetan las preferencias de calidad del encabezado, por ejemplo `en;q=0.5,es;q=0.9`. Las variantes regionales como `es-BO` utilizan su idioma padre cuando está soportado. Si falta el encabezado o no hay un idioma admitido, se utiliza el predeterminado. No se selecciona el idioma mediante cookies o parámetros de consulta.

## Configuración

En `src/Web.Api/appsettings.json`:

```json
{
  "Localization": {
    "DefaultCulture": "es",
    "SupportedCultures": ["es", "en"]
  }
}
```

`DefaultCulture` debe estar incluido en `SupportedCultures`. Puede reemplazarse mediante `Localization__DefaultCulture`. La configuración se aplica a solicitudes HTTP; los procesos fuera de una solicitud utilizan su cultura de ejecución y el recurso base inglés cuando no hay traducción.

## Alcance

- Logs propios de inicio, finalización y error de comandos y consultas.
- Log y respuesta genérica del manejador global de excepciones.
- Descripciones de errores de usuarios, tareas y validación.
- Mensajes de validación de FluentValidation y nombres visibles de campos.

Los códigos de error, tipos, propiedades JSON, nombres de comandos/consultas y códigos HTTP permanecen estables. Esta funcionalidad no corrige la semántica HTTP de errores preexistentes.

Los mensajes internos del runtime, de librerías externas y de excepciones de programación no se traducen con este catálogo. Las respuestas automáticas de autenticación, autorización y rate limiting conservan su comportamiento actual.

## Logs estructurados

| Evento | ID | Campo |
| --- | --- | --- |
| `Logs.CommandProcessing` | 1000 | `Command` |
| `Logs.CommandCompleted` | 1001 | `Command` |
| `Logs.CommandFailed` | 1002 | `Command` |
| `Logs.QueryProcessing` | 1010 | `Query` |
| `Logs.QueryCompleted` | 1011 | `Query` |
| `Logs.QueryFailed` | 1012 | `Query` |
| `Logs.UnhandledException` | 1099 | Excepción |

Por ejemplo, el evento 1002 se muestra como `Comando RegisterUserCommand completado con error` en español y `Completed command RegisterUserCommand with error` en inglés. Busca y agrupa por ID de evento y campos estructurados, ya que el texto y la plantilla cambian por idioma.

Los errores de handlers agregan al scope `Error`, `ErrorCode` y `ErrorDescription`. No se registran los cuerpos de comandos ni contraseñas para obtener traducciones.

## Agregar traducciones

Los recursos están en `src/SharedKernel/Localization`:

- `Messages.resx`: texto base en inglés y respaldo para claves traducibles.
- `Messages.es.resx`: traducciones al español.
- `Messages.cs`: consulta los recursos usando `CultureInfo.CurrentUICulture`.

Para agregar otro idioma, crea `Messages.<idioma>.resx` con las mismas claves y añade el idioma a `SupportedCultures`. Si falta una traducción, ResourceManager utiliza el recurso padre o el recurso base; una clave desconocida conserva el texto de respaldo suministrado por el código.

Preserva exactamente los placeholders de los logs (`{Command}`, `{Query}`) y los parámetros posicionales de errores (`{0}`). No traduzcas esos identificadores.

`Error.Description` se resuelve al leerlo, para que los errores estáticos compartidos puedan usarse con solicitudes de distintos idiomas. Su código y sus datos originales no cambian. Para conservar un mensaje fuera del contexto de una solicitud, captura su descripción en ese contexto.

Los validadores usan `WithName` con una función que consulta los recursos durante la validación. FluentValidation selecciona sus plantillas incorporadas según la cultura de la solicitud. Al añadir un idioma, verifica también que sus mensajes de validación estén disponibles.

## Verificación

`tests/IntegrationTests/Localization/LocalizationTests.cs` comprueba selección y respaldo de idiomas, preferencias regionales, validaciones, aislamiento entre solicitudes concurrentes, errores estáticos compartidos y campos estructurados de logs. Estas pruebas requieren Docker, como el resto de IntegrationTests.
