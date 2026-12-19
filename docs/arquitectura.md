# Arquitectura del sistema

[Volver al inicio](../README.md)

---

## Modelo C4 — Nivel 1: Contexto del sistema

Muestra quién interactúa con la plataforma DGII Consulta Fiscal y con qué sistemas externos se integra.

```mermaid
flowchart TB
    User["👤 Usuario / Contribuyente / Analista<br/>(Navegador web)"]
    Dev["👤 Desarrollador / Integrador<br/>(Swagger UI / Postman)"]
    Admin["👤 Administrador de despliegue<br/>(GitHub / Railway)"]

    System["🏢 DGII · Consulta Fiscal<br/>(Sistema de software)<br/>Permite autenticarse y consultar contribuyentes,<br/>comprobantes fiscales, catálogos e ITBIS."]

    GHA["☁️ GitHub Actions + GHCR<br/>(Sistema externo)<br/>Compila, prueba y publica la imagen Docker."]
    Railway["☁️ Railway<br/>(Sistema externo)<br/>Ejecuta el contenedor de la API y PostgreSQL 17."]

    User -->|"Consulta y autenticación (HTTPS)"| System
    Dev -->|"Consumo API con JWT Bearer (HTTPS)"| System
    Admin -->|"Push a main / Configura secretos"| GHA
    GHA -->|"Publica imagen y despliega"| Railway
    Railway -.->|"Hospeda"| System
```

---

## Modelo C4 — Nivel 2: Contenedores

Muestra los contenedores ejecutables y almacenes de datos que forman la solución.

```mermaid
flowchart TB
    User["👤 Usuario<br/>(Navegador)"]
    Client["👤 Integrador<br/>(Postman / Swagger)"]

    subgraph Boundary["DGII · Consulta Fiscal"]
        SPA["📦 Frontend SPA<br/>(React 19 · TypeScript · Vite)<br/>Compilado en src/Web.Api/wwwroot.<br/>Auth con cookies HttpOnly + refresh silencioso."]
        API["📦 Web.Api<br/>(ASP.NET Core 10 · Minimal APIs)<br/>Endpoints /api/auth/* y fiscales,<br/>JWT, Rate Limiting, HybridCache, Swagger."]
        DB[("🗄️ PostgreSQL 17<br/>Esquema 'fiscal' (vistas, funciones,<br/>procedimientos, índices).<br/>Esquema 'public' (users, refresh_tokens,<br/>dgii_migraciones, __EFMigrationsHistory).")]
    end

    User -->|"HTTPS"| SPA
    SPA -->|"JSON / HTTPS<br/>credentials: same-origin<br/>(Cookies HttpOnly)"| API
    Client -->|"JSON / HTTPS<br/>Authorization: Bearer JWT"| API
    API -->|"Npgsql / EF Core /<br/>CALL fiscal.*"| DB
```

---

## Modelo C4 — Nivel 3: Componentes (Backend + Frontend)

Detalla los bloques internos de la aplicación y cómo fluyen las dependencias y solicitudes.

```mermaid
flowchart TB
    User["Usuario / Navegador / Postman / Swagger"]

    subgraph FE["Frontend (frontend/src/)"]
        Pages["pages/<br/>LoginPage · ConsultaPage"]
        Comps["components/<br/>Header · FilterBar · ContribuyenteList<br/>DetailPanel · SummaryBanner · ComprobanteTable<br/>Pagination · StatusMessage"]
        Hooks["hooks/<br/>useAuth · useApi · useDebounce"]
        Svcs["services/<br/>apiClient · authService · fiscalService"]
        Pages --> Comps
        Pages --> Hooks
        Hooks --> Svcs
    end

    subgraph API["Web.Api (ASP.NET Core 10)"]
        MW["Middleware<br/>Security Headers · Auth (JWT / Cookie HttpOnly)<br/>Rate Limiting (Global + Auth)"]
        AuthEP["Endpoints /api/auth/*<br/>register · login · refresh · logout · me"]
        FiscalEP["Endpoints fiscales<br/>/catalogos · /contribuyentes · /comprobantes<br/>/consulta/contribuyentes · /consulta/.../comprobantes"]
        Swagger["Swagger UI<br/>(Bearer Authorize)"]
        MW --> AuthEP
        MW --> FiscalEP
        Swagger -.-> MW
    end

    subgraph APP["Application (CQRS + Decoradores)"]
        Decorators["LoggingDecorator · ValidationDecorator"]
        FiscalQ["Fiscal Queries (IQueryHandler)<br/>Catalogos/Get · Contribuyentes/* · Comprobantes/*"]
        UsersC["Users Commands (ICommandHandler)<br/>Register · Login · Refresh"]
        Cache["HybridCache<br/>L1 memoria (5 min) / L2 opcional (10 min)<br/>Clave: 'fiscal-catalogos'"]
        Decorators --> FiscalQ
        Decorators --> UsersC
        FiscalQ --> Cache
    end

    subgraph DOM["Domain"]
        FiscalDom["Fiscal (sealed records inmutables)<br/>Contribuyente · Comprobante · Estatus<br/>TipoContribuyente · TipoDocumento · ParametroImpuesto"]
        UsersDom["Users (Entity)<br/>User · RefreshToken"]
    end

    subgraph INFRA["Infrastructure"]
        RegProc["RegistroProcedimientos (partial)<br/>Contribuyentes · Comprobantes · Catalogos"]
        RegEf["RegistroEf<br/>(EF Core solo lectura)"]
        Init["InicializadorFiscal<br/>(SQL 001..006)"]
        AuthInfra["ApplicationDbContext · UsuariosAuthExtensions<br/>PasswordHasher (PBKDF2-SHA512) · TokenProvider (JWT)"]
    end

    subgraph DB["PostgreSQL 17"]
        FiscalSchema[("Esquema fiscal<br/>tablas, vistas, funciones,<br/>procedimientos, índices")]
        PublicSchema[("Esquema public<br/>users, refresh_tokens,<br/>dgii_migraciones")]
    end

    User -->|"HTTP / HTTPS"| FE
    User -.->|"Bearer JWT"| API
    Svcs -->|"Cookies HttpOnly<br/>(dgii_token / dgii_refresh)"| MW
    AuthEP --> Decorators
    FiscalEP --> Decorators
    FiscalQ --> RegProc
    FiscalQ -.->|"Fiscal:Modo = EntityFramework"| RegEf
    UsersC --> AuthInfra
    FiscalQ --> FiscalDom
    UsersC --> UsersDom
    RegProc --> FiscalSchema
    RegEf --> FiscalSchema
    Init --> FiscalSchema
    AuthInfra --> PublicSchema
```

---

## Dependencias entre proyectos (.NET)

```mermaid
flowchart TD
    Host["Aspire.AppHost"] --> Api["Web.Api"]
    Api --> Infra["Infrastructure"]
    Api --> Defaults["Aspire.ServiceDefaults"]
    Infra --> App["Application"]
    App --> Domain["Domain"]
    Domain --> Kernel["SharedKernel"]
```

| Proyecto | Responsabilidad |
| --- | --- |
| `src/SharedKernel` | `Entity`, `IDomainEvent`, `Result`, `Error` y contrato del reloj (`IDateTimeProvider`) |
| `src/Domain` | Modelos fiscales inmutables (`sealed record`) y entidades `User` / `RefreshToken` (`TodoItem` de plantilla) |
| `src/Application` | Casos de uso CQRS (`IQueryHandler` / `ICommandHandler`), `HybridCache`, `FiscalCacheKeys`, validación y logging |
| `src/Infrastructure` | `RegistroProcedimientos` (clases parciales), `RegistroEf`, migraciones SQL `001`–`006`, `ApplicationDbContext`, `PasswordHasher`, `TokenProvider` |
| `src/Web.Api` | Minimal APIs (`IEndpoint`), autenticación JWT + cookies `HttpOnly`, Rate Limiting, cabeceras de seguridad, Swagger y archivos estáticos (`wwwroot`) |
| `src/Aspire.ServiceDefaults` | OpenTelemetry, health checks, resiliencia HTTP y descubrimiento de servicios |
| `src/Aspire.AppHost` | Orquestación local de PostgreSQL 17, `Web.Api` y `frontend` (Vite) |

---

## Flujo de una solicitud

1. Un endpoint implementa `IEndpoint`; `Web.Api` los descubre por reflexión (`AddEndpoints`).
2. Pasa por los middlewares: cabeceras de seguridad (`X-Content-Type-Options`, `X-Frame-Options`, `Referrer-Policy`, `Permissions-Policy`), autenticación (`Authorization: Bearer` o cookie `dgii_token`), autorización y Rate Limiting.
3. El endpoint construye un comando o consulta CQRS e invoca su handler (`IQueryHandler<,>` / `ICommandHandler<,>`) registrado con Scrutor.
4. `LoggingDecorator` registra la operación; los comandos pasan por `ValidationDecorator` (FluentValidation).
5. En consultas fiscales, `GetCatalogosQueryHandler` usa `HybridCache` (`"fiscal-catalogos"`). Las demás consultan PostgreSQL vía `RegistroProcedimientos` (`CALL fiscal.*`) o `RegistroEf` según `Fiscal:Modo`.
6. Devuelve `Result<T>` convertido en respuesta HTTP JSON o `ProblemDetails`.

---

## Autenticación y gestión de sesiones

- **Registro (`POST /api/auth/register`):** valida e inserta el usuario en `public.users` con contraseña hasheada mediante **PBKDF2-SHA512** (500,000 iteraciones).
- **Login (`POST /api/auth/login`):** recibe `{ email, password }`, valida contra PostgreSQL, genera un **JWT (HMAC-SHA256)** y un **Refresh Token** persistido en `public.refresh_tokens` (7 días). Establece las cookies **`HttpOnly` + `Secure` + `SameSite=Lax`** (`dgii_token` y `dgii_refresh`) y devuelve también los tokens en JSON para Swagger y Postman.
- **Refresh (`POST /api/auth/refresh`):** rota el `RefreshToken` (desde cookie `dgii_refresh` o body) e invalida el anterior. El frontend lo ejecuta automáticamente de forma silenciosa ante un `401`.
- **Sesión actual (`GET /api/auth/me`):** devuelve `{ usuario }` del token activo.
- **Logout (`POST /api/auth/logout`):** elimina el `RefreshToken` en PostgreSQL y borra ambas cookies.
- **Seed inicial:** `InicializarUsuariosAsync` crea el usuario administrador configurado en `Auth:Usuario` + `Auth:ClaveHash` (o `Auth:Clave`) si aún no existe en BD.

---

## Estrategia de pruebas

| Proyecto | Alcance y dependencias |
| --- | --- |
| `Application.UnitTests` | Handlers CQRS, validadores y `HybridCache` (`NSubstitute`, `Shouldly`, `EF InMemory`) |
| `ArchitectureTests` | Reglas de dependencia entre capas (`NetArchTest`) |
| `IntegrationTests` | API hospedada con `WebApplicationFactory`, JWT, rotación de `RefreshToken`, filtros de catálogos en ambos modos (`Procedimientos` y `EntityFramework`) y PostgreSQL 17 real (`Testcontainers`) |

Consulta los comandos de ejecución y despliegue (GitHub Actions + GHCR + Railway) en el [README](../README.md).
