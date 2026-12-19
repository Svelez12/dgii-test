# Configuración y operación

[Volver al inicio](../README.md)

## Configuración

La API carga `appsettings.json` y el archivo del entorno. Los perfiles de desarrollo activan `Development`. Los secretos de usuario de Web.Api y las variables de entorno permiten reemplazar valores; Aspire inyecta la conexión del recurso PostgreSQL al iniciar el servicio.

| Clave | Variable de entorno | Uso |
| --- | --- | --- |
| `ConnectionStrings:Database` | `ConnectionStrings__Database` | Conexión PostgreSQL |
| `Jwt:Secret` | `Jwt__Secret` | Clave de firma HMAC-SHA256 |
| `Jwt:Issuer` | `Jwt__Issuer` | Emisor del JWT |
| `Jwt:Audience` | `Jwt__Audience` | Audiencia del JWT |
| `Jwt:ExpirationInMinutes` | `Jwt__ExpirationInMinutes` | Duración del access token; desarrollo: 60 |
| `RateLimiting:Global:PermitLimit` | `RateLimiting__Global__PermitLimit` | Solicitudes globales por ventana; 100 |
| `RateLimiting:Global:WindowInSeconds` | `RateLimiting__Global__WindowInSeconds` | Ventana global; 60 segundos |
| `RateLimiting:Authentication:PermitLimit` | `RateLimiting__Authentication__PermitLimit` | Solicitudes de autenticación; 10 |
| `RateLimiting:Authentication:WindowInSeconds` | `RateLimiting__Authentication__WindowInSeconds` | Ventana de autenticación; 60 segundos |
| `OTEL_EXPORTER_OTLP_ENDPOINT` | `OTEL_EXPORTER_OTLP_ENDPOINT` | Destino OTLP; habilita el exportador cuando tiene valor |

`appsettings.json` deja vacíos la conexión y los parámetros de JWT, y fija la duración en cero. Configura esos valores al ejecutar fuera de Development. La vigencia de refresh tokens es de siete días en el código, no una opción de configuración.

Para guardar una clave propia en desarrollo, reemplaza el texto del ejemplo por una clave aleatoria de al menos 32 bytes:

```powershell
dotnet user-secrets set 'Jwt:Secret' '<clave-aleatoria-de-al-menos-32-bytes>' --project src/Web.Api
```

Los secretos de AppHost y Web.Api tienen identificadores distintos. Guarda la configuración de la API en Web.Api.

## Ejecución directa de la API

Con PostgreSQL ya disponible, sustituye los valores de conexión por los de tu instancia:

```powershell
$env:ConnectionStrings__Database = 'Host=localhost;Port=5432;Database=clean-architecture;Username=<usuario>;Password=<contraseña>'
dotnet run --project src/Web.Api --launch-profile http
```

Este perfil utiliza `http://localhost:5000` y Development. La conexión incluida en `appsettings.Development.json` usa el host `postgres`; no es una dirección válida para cualquier ejecución local. AppHost la reemplaza automáticamente cuando se usa Aspire.

## Datos y migraciones

AppHost usa PostgreSQL 17 y monta `../../.containers/db` desde el proyecto AppHost en `/var/lib/postgresql/data`. Los datos sobreviven al reinicio del contenedor.

La API aplica las migraciones automáticamente solo en Development. Para otros entornos se necesita un paso explícito de migración antes de servir tráfico. No se define aquí un despliegue automatizado.

Para trabajar con las migraciones, necesitas la herramienta `dotnet-ef` compatible con EF Core 10 y configurar la conexión y los valores JWT de Web.Api. Ejemplos desde la raíz del proyecto:

```powershell
dotnet ef migrations add NombreDelCambio --project src/Infrastructure --startup-project src/Web.Api --output-dir Database/Migrations
dotnet ef database update --project src/Infrastructure --startup-project src/Web.Api
```

El primer comando genera archivos y debe usarse únicamente cuando exista un cambio de modelo. El segundo modifica la base de datos de la conexión configurada. Revisa la migración y su base de destino antes de aplicarla fuera del entorno local.

## Observabilidad

Aspire.ServiceDefaults incorpora logs OpenTelemetry, métricas de ASP.NET Core, HTTP, runtime y Npgsql, y trazas de HTTP, ASP.NET Core, EF Core y Npgsql. Con AppHost, el dashboard permite consultar los recursos y su telemetría.

- `/health`: comprueba los servicios registrados, incluida la conexión PostgreSQL; está mapeado en todos los entornos.
- `/alive`: comprueba el estado de vida del proceso, solo en Development.
- `/swagger`: interfaz de API, solo en Development.

La exportación OTLP se activa si `OTEL_EXPORTER_OTLP_ENDPOINT` está definido. Aunque el archivo de desarrollo contiene una sección `Serilog` con una dirección de Seq, el arranque actual usa OpenTelemetry y AppHost no inicia Seq.

## Problemas frecuentes

| Síntoma | Comprobación |
| --- | --- |
| PostgreSQL no inicia | Docker debe estar disponible con contenedores Linux; revisa la descarga de `postgres:17` y los permisos del montaje |
| Error de restauración | Revisa SDK .NET 10, acceso a NuGet y disponibilidad de las versiones exactas declaradas |
| Error de conexión ejecutando Web.Api directamente | Configura `ConnectionStrings__Database`; el host `postgres` del archivo de desarrollo puede no resolverse |
| Error al generar JWT | Verifica clave, emisor, audiencia y duración positiva |
| 403 al consultar un usuario | `PermissionProvider` no concede `users:access` todavía |
| 429 | Espera la siguiente ventana o revisa los límites configurados |
| Swagger no aparece | Comprueba que el entorno sea Development y que accedes a Web.Api |
| Fallan las pruebas de integración al iniciar | Comprueba Docker y la disponibilidad de PostgreSQL 17 para Testcontainers |
| No aparecen trazas externas | Revisa el destino OTLP y su conectividad |

## Aspectos pendientes de la plantilla
El código aún requiere implementar el origen real de permisos. No configura caché distribuida, outbox, ni un proceso de despliegue y migración de producción. Estos componentes deben diseñarse según las necesidades de la aplicación que se construya sobre la plantilla.

