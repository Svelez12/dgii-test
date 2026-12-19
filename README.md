# DGII · Consulta fiscal

Aplicación de demostración de solo lectura con React, ASP.NET Core 10 y PostgreSQL 17. Datos ficticios. La API requiere autenticación **JWT Bearer** (excepto `POST /api/auth/register`, `POST /api/auth/login`, `POST /api/auth/refresh` y `POST /api/auth/logout`).

- **Arquitectura y diagramas C4:** [docs/arquitectura.md](docs/arquitectura.md)
- **Colección de Postman:** [postman/README.md](postman/README.md)

## Requisitos

- **.NET SDK 10**
- **Node.js 22.20** o compatible (para desarrollo/compilación del frontend)
- **PostgreSQL 17** (vía Docker, Aspire o clúster local)
- **Postman** (opcional, para probar la colección)

## Paso a paso para ejecutar la aplicación

### 1. Configurar secretos (obligatorio antes de iniciar `Web.Api`)

Los secretos de autenticación **no** se guardan en `appsettings*.json`. En desarrollo local, configúralos con `.NET User Secrets`:

```powershell
dotnet user-secrets set "Jwt:Secret" "<clave-secreta-minimo-32-caracteres>" --project src/Web.Api/Web.Api.csproj
dotnet user-secrets set "Auth:Usuario" "admin" --project src/Web.Api/Web.Api.csproj
dotnet user-secrets set "Auth:Clave" "<tu-clave-local>" --project src/Web.Api/Web.Api.csproj
```

- `Jwt:Secret` es la clave simétrica (`HMAC-SHA256`) usada para firmar y validar los tokens JWT (no es la contraseña del usuario).
- `Auth:Usuario` y `Auth:Clave` son las credenciales para iniciar sesión en `POST /api/auth/login`.
- Si no configuras `Jwt:Secret` (o tiene menos de 32 caracteres), la API fallará al arrancar.

### 2. Iniciar la aplicación

#### Opción A: Desarrollo con Aspire (recomendado)

```powershell
dotnet run --project src/Aspire.AppHost
```

Aspire usa `ConnectionStrings:Database` de sus secretos de usuario si está definida; de lo contrario inicia un contenedor `postgres:17` con volumen propio.

En el equipo de desarrollo con el clúster portátil ya instalado (`127.0.0.1:55437`):

```powershell
./scripts/start-local.ps1
```

URLs disponibles:
- **Frontend (React + Vite):** `http://localhost:5173`
- **API:** `https://localhost:5001` (o `http://localhost:5000` si ejecutas `Web.Api` directamente)
- **Swagger UI:** `https://localhost:5001/swagger` (o `http://localhost:5000/swagger`)
- **Panel de Aspire:** `https://localhost:17168` (usar el enlace de la consola para autenticarse)

#### Opción B: Ejecutar `Web.Api` por separado

Asegúrate de tener PostgreSQL accesible y `ConnectionStrings:Database` configurado en los user secrets de `src/Web.Api/Web.Api.csproj`, compila el frontend si deseas servirlo desde la API y ejecuta:

```powershell
npm --prefix frontend ci
npm --prefix frontend run build
dotnet run --project src/Web.Api/Web.Api.csproj
```

#### Opción C: Docker Compose

Define las variables de entorno requeridas y levanta los contenedores:

```powershell
$env:POSTGRES_PASSWORD="<password-postgres>"
$env:JWT_SECRET="<clave-secreta-minimo-32-caracteres>"
$env:AUTH_USUARIO="admin"
$env:AUTH_CLAVE_HASH="<hash-pbkdf2-sha512>" # o AUTH_CLAVE solo para pruebas locales
docker compose up --build
```

La web se sirve en `http://localhost:8080`. El volumen `dgii-data` conserva PostgreSQL entre reinicios y no se expone el puerto de la base.

> Al iniciar, si `Fiscal:Inicializar` es `true`, `InicializadorFiscal` aplica automáticamente las migraciones SQL pendientes en `src/Infrastructure/Fiscal/Sql` (incluida `005_filtros_catalogos.sql`).

## Paso a paso para probar

### 1. Desde el frontend

1. Abre `http://localhost:5173` (o `http://localhost:5000` / `http://localhost:8080` según el modo).
2. En la pantalla de **Iniciar sesión**, ingresa tu usuario/correo y contraseña (o crea una cuenta nueva con **Crear cuenta**).
3. El backend emite cookies **`HttpOnly` + `Secure` + `SameSite=Lax`** (`dgii_token` y `dgii_refresh`). Cuando el access token expira, el frontend intenta refrescarlo silenciosamente vía `POST /api/auth/refresh` antes de redirigir al login.
4. Prueba la búsqueda por nombre/RNC/cédula, el filtro de fechas (**Desde** / **Hasta**) y los filtros de catálogos (**Estatus**, **Tipo**, **Documento**).
5. Al pulsar **Cerrar sesión**, el backend revoca el `RefreshToken` en PostgreSQL y elimina ambas cookies.

### 2. Desde Swagger UI

1. Abre `/swagger`.
2. Ejecuta `POST /api/auth/login` con:
   ```json
   {
     "email": "admin",
     "password": "<tu-clave-local>"
   }
   ```
3. Copia el valor del campo `token` de la respuesta.
4. Haz clic en el botón **Authorize** (parte superior derecha), pega el token **sin** el prefijo `Bearer ` y pulsa **Authorize** → **Close**.
5. Ejecuta cualquier endpoint protegido (por ejemplo `GET /api/catalogos` o `GET /api/consulta/contribuyentes`).

### 3. Desde Postman

1. Importa [DGII.postman_collection.json](postman/DGII.postman_collection.json) y [Local.postman_environment.json](postman/Local.postman_environment.json).
2. Selecciona el entorno **DGII API - Local** y completa la variable `clave` con tu contraseña local (y verifica `baseUrl` y `usuario`).
3. Ejecuta **Auth → Iniciar sesión (obtener JWT)**. El script de prueba guarda automáticamente el token en la variable `token` (entorno y colección).
4. Ejecuta cualquier otra petición de la colección; todas heredan `Authorization: Bearer {{token}}`.

## Endpoints principales

| Método | Ruta | Auth | Descripción |
| --- | --- | --- | --- |
| `POST` | `/api/auth/register` | Pública | Registra un usuario nuevo en PostgreSQL (contraseña hasheada con PBKDF2-SHA512). |
| `POST` | `/api/auth/login` | Pública | Valida credenciales contra PostgreSQL, emite cookies `HttpOnly` y devuelve `{ token, refreshToken, expiraEn, usuario }`. |
| `POST` | `/api/auth/refresh` | Pública | Rota el `RefreshToken` (desde cookie `dgii_refresh` o body) y emite un nuevo JWT. |
| `GET` | `/api/auth/me` | Bearer / Cookie | Devuelve `{ usuario }` de la sesión activa. |
| `POST` | `/api/auth/logout` | Pública | Revoca el `RefreshToken` en PostgreSQL y elimina las cookies de sesión. |
| `GET` | `/api/catalogos` | Bearer | Estatus, tipos de contribuyente, tipos de documento y versiones de impuestos. |
| `GET` | `/api/contribuyentes` | Bearer | Lista completa de contribuyentes. |
| `GET` | `/api/contribuyentes/{id}/comprobantes` | Bearer | Detalle y comprobantes de un contribuyente (`404` si no existe). |
| `GET` | `/api/comprobantes` | Bearer | Lista completa de comprobantes. |
| `GET` | `/api/consulta/contribuyentes` | Bearer | Paginación y filtros (`pagina`, `tamano`, `buscar`, `desde`, `hasta`, `estatus`, `tipo`, `documento`). |
| `GET` | `/api/consulta/contribuyentes/{id}/comprobantes` | Bearer | Comprobantes paginados por contribuyente (`pagina`, `tamano`, `desde`, `hasta`). |

Cada factura expone `fechaEmision`, `tasaItbis` en puntos porcentuales e `itbis` redondeado a dos decimales antes de sumar. Para compatibilidad se conserva `itbis18` únicamente cuando la tasa es 18 %.

## Configuración fiscal

| Opción | Comportamiento |
| --- | --- |
| `Fiscal__Modo` | `Procedimientos` por defecto (`RegistroProcedimientos`, dividido en clases parciales por dominio). `EntityFramework` usa consultas LINQ de solo lectura (`RegistroEf`). En Compose usar `FISCAL_MODO`. |
| `Fiscal__Inicializar` | Aplica scripts incrustados una vez, con transacción, bloqueo y registro en `public.dgii_migraciones`. Activado en desarrollo y Compose. |
| `Fiscal__Demo` | Inserta ocho contribuyentes y once facturas al inicializar. Desactivar antes del primer inicio con datos propios. |

Las migraciones están en [Fiscal/Sql](src/Infrastructure/Fiscal/Sql). Para despliegues separados, ejecutar la inicialización con la cuenta de migración, desactivarla y limitar la cuenta de consulta a `USAGE` de `fiscal`, `SELECT` de vistas y catálogos y `EXECUTE` de los procedimientos.

## Registro y cambios de tasa (SQL)

Ejemplo transaccional con datos ficticios (`ROLLBACK` descarta el ensayo):

```sql
BEGIN;
CALL fiscal.guardar_contribuyente('000000123', 'EJEMPLO', 'J', 'A', 'RNC');
CALL fiscal.programar_impuesto('ITBIS', DATE '2030-01-01', 16.50);
CALL fiscal.registrar_comprobante('000000123', 'E310000000101', DATE '2029-12-31', 100);
CALL fiscal.registrar_comprobante('000000123', 'E310000000102', DATE '2030-01-01', 100);
CALL fiscal.listar_comprobantes('000000123', NULL);
ROLLBACK;
```

`guardar_contribuyente` permite actualizar nombre, tipo y estatus con el mismo identificador. Se elige la tasa con la fecha de inicio más reciente que no supere la fecha de emisión; una versión nueva no recalcula comprobantes registrados.

## Pruebas automatizadas

```powershell
dotnet test CleanArchitecture.sln
```

Las pruebas de integración usan Testcontainers con Docker o, si se configura `ConnectionStrings:FiscalTests` en los secretos de `IntegrationTests`, un servidor PostgreSQL de pruebas con permiso `CREATEDB`.

## Despliegue en GitHub Actions + GHCR + Railway

El repositorio ya incluye:
- [.github/workflows/build.yml](.github/workflows/build.yml): CI en `push` y `pull_request` a `main` (`tsc --noEmit && vite build` del frontend + `dotnet build/test/publish`).
- [.github/workflows/deploy.yml](.github/workflows/deploy.yml): construye y publica la imagen Docker (API + frontend) en **GitHub Container Registry** (`ghcr.io/<usuario>/<repo>:latest`) y, si configuras `RAILWAY_SERVICE` y `RAILWAY_TOKEN`, ejecuta `railway up --detach`.
- [railway.json](railway.json): indica a Railway que compile desde `src/Web.Api/Dockerfile` con health check en `/health`.

### Pasos en Railway

1. Crea un proyecto en **Railway** y agrega un servicio **PostgreSQL**.
2. Agrega un servicio conectado a este repositorio de **GitHub** (Railway detecta automáticamente `railway.json` y `src/Web.Api/Dockerfile`, y el contenedor escucha en el puerto dinámico `$PORT`).
3. Configura estas **Variables** en el servicio de la API en Railway:

| Variable | Valor |
| --- | --- |
| `ConnectionStrings__Database` | `Host=${{Postgres.PGHOST}};Port=${{Postgres.PGPORT}};Database=${{Postgres.PGDATABASE}};Username=${{Postgres.PGUSER}};Password=${{Postgres.PGPASSWORD}}` |
| `Jwt__Secret` | Clave aleatoria segura de **al menos 32 caracteres** |
| `Jwt__Issuer` | `dgii-api` |
| `Jwt__Audience` | `dgii-web` |
| `Jwt__ExpirationInMinutes` | `60` |
| `Auth__Usuario` | Correo o usuario administrador inicial |
| `Auth__ClaveHash` | Hash PBKDF2-SHA512 (recomendado) o `Auth__Clave` solo para pruebas |
| `Fiscal__Inicializar` | `true` |
| `Fiscal__Demo` | `true` (poner `false` si usarás datos propios) |
| `Fiscal__Modo` | `Procedimientos` |

4. *(Opcional)* Si prefieres disparar el despliegue desde GitHub Actions en vez del auto-deploy nativo de Railway:
   - En GitHub → **Settings → Secrets and variables → Actions**:
     - **Secret:** `RAILWAY_TOKEN` (token del proyecto en Railway)
     - **Variable:** `RAILWAY_SERVICE` (nombre o ID del servicio de la API en Railway)
