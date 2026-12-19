# Postman - DGII API

Archivos disponibles en esta carpeta:

- `DGII.postman_collection.json`: colección actualizada con todos los endpoints de la API (`Auth`, `Catálogos`, `Contribuyentes`, `Comprobantes`).
- `Local.postman_environment.json`: variables de entorno para desarrollo local (`http://localhost:5000`).

## Uso rápido

1. Importa ambos archivos en Postman y selecciona el entorno **DGII API - Local**.
2. Ejecuta **Auth → Iniciar sesión (obtener JWT)**. El script guarda automáticamente el token en la variable `token` (entorno y colección).
3. Ejecuta cualquiera de las demás peticiones; todas heredan `Authorization: Bearer {{token}}`.
